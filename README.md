# Liar Game

A small .NET 10 Blazor app and ASP.NET Core API for playing Liar Game (Imposter) online. Players enter a name and an alphanumeric room code. The first player using a code creates the room; anyone using the same code joins that game. Room codes are case-insensitive. Each room has an independent in-memory game; a player starts a round, and the API randomly chooses a word, a liar, and the first player. Each player sees their own assignment and submits a public clue from their own device. Clues are shown in turn order to everyone in the room; submissions containing a secret or a 3+ character fragment of it are rejected.

Before the first clue, a strict majority of eligible players can skip the word without changing the liar. During a round, a strict majority can call an early vote; otherwise voting starts automatically after three complete passes through the active players. After a vote, turns resume with the next eligible player and the three-pass count resets. Each eligible player gets one private ballot (self-votes are allowed). A tie expels nobody; an innocent player voted out spectates until the next round, and the remaining players can vote again. If the liar gets the most votes, or fewer than three eligible players remain, the round ends and the liar and word are revealed.

## Run locally

Start the API:

```powershell
dotnet run --project LiarGame.Api
```

Start the Blazor app in another terminal:

```powershell
dotnet run --project LiarGame.Web
```

Open the web URL printed by the frontend. The API Swagger UI is at <http://localhost:5090/swagger>. The frontend expects the API at `http://localhost:5090/`; change `ApiBaseUrl` in `LiarGame.Web/appsettings.json` if needed.

Use `POST /api/words` in Swagger to add a word, category, and broad hint shown to the liar if they go first. `GET /api/words` lists word/category pairs without exposing hints:

```json
{
  "word": "Pineapple",
  "category": "Food",
  "hint": "tropical"
}
```

Room rosters and game state are isolated and held in memory; rooms expire after 24 hours without activity and all rooms reset when the API restarts. The word catalog is shared across rooms, including words added through Swagger, and also resets when the API restarts. No database is required for this MVP.

Players can use **Leave game** to remove themselves immediately. Players who stop sending heartbeats are removed after 15 minutes; if someone leaves or times out during a round, that round ends so remaining assignments stay valid.

The app saves a random device ID, player name, and room code in browser storage, so a new tab or browser session in the same browser profile reconnects to the player in the same room instead of adding another seat. Different browsers or browser profiles on the same physical device have separate IDs. Share the room code with everyone who should play together.

## Deploy to Google Cloud

The GitHub Actions workflow builds and tests on pull requests. A push to `main` or a manual run from `main` publishes self-contained Linux x64 apps, bootstraps the configured Ubuntu VM, and deploys through Google Cloud IAP. The API listens only on loopback; Caddy serves the site over HTTPS and supports Blazor's persistent connection. Deployments restart the API, which clears the in-memory lobby and any words added through Swagger.

### Prepare the VM once

Use an Ubuntu VM with an external static IP. Create a DNS `A` record for the site hostname pointing to that IP. Add the network tag `liargame-vm` to the VM, then allow inbound TCP ports 80 and 443 to that tag. For SSH, disable public SSH ingress and allow TCP 22 only from Google's IAP range `35.235.240.0/20` to the VM tag. Enable OS Login for the VM. The bootstrap script installs Caddy, configures the two systemd services, and is also rerun by every deployment.

The current VM uses Ubuntu 26.10, an interim release with a shorter support window than an LTS release. For a VM intended to stay in service, prefer Ubuntu 26.04 LTS when creating a replacement.

Before enabling OS Login, grant your Google account `roles/compute.osAdminLogin` (needed for `sudo`) and, if connecting through IAP, `roles/iap.tunnelResourceAccessor`. Grant OS Login at the project level for users connecting through the Google Cloud console or CLI. If the VM has an attached service account, also grant `roles/iam.serviceAccountUser` on that service account.

### Configure GitHub and Google Cloud

Create a GitHub Actions environment named `production`. Add these **environment variables**:

| Variable | Value |
| --- | --- |
| `GCP_PROJECT_ID` | Google Cloud project ID |
| `GCP_WIF_PROVIDER` | Full Workload Identity Provider resource name |
| `GCP_DEPLOY_SERVICE_ACCOUNT` | Service account email used by GitHub Actions |
| `GCE_INSTANCE` | Compute Engine instance name |
| `GCE_ZONE` | Instance zone |
| `SITE_HOSTNAME` | Public site hostname, for example `liarchallenge.com` |

Configure Workload Identity Federation for GitHub Actions rather than storing a service-account key. From Cloud Shell, set `PROJECT_ID`, `INSTANCE`, and `ZONE` to your values, then run:

```bash
PROJECT_ID=your-gcp-project-id
INSTANCE=your-instance-name
ZONE=us-central1-a
PROJECT_NUMBER="$(gcloud projects describe "$PROJECT_ID" --format='value(projectNumber)')"
SA_NAME=liargame-deployer
SA_EMAIL="$SA_NAME@$PROJECT_ID.iam.gserviceaccount.com"
POOL_ID=github-actions
PROVIDER_ID=liargame
REPOSITORY=pcatroppa/liargame

gcloud services enable compute.googleapis.com iap.googleapis.com iam.googleapis.com \
  iamcredentials.googleapis.com sts.googleapis.com --project="$PROJECT_ID"
gcloud iam service-accounts create "$SA_NAME" --project="$PROJECT_ID"
gcloud iam workload-identity-pools create "$POOL_ID" --location=global \
  --display-name="GitHub Actions" --project="$PROJECT_ID"
gcloud iam workload-identity-pools providers create-oidc "$PROVIDER_ID" \
  --location=global --workload-identity-pool="$POOL_ID" \
  --display-name="Liar Game deploy" \
  --issuer-uri="https://token.actions.githubusercontent.com/" \
  --attribute-mapping="google.subject=assertion.sub,attribute.repository=assertion.repository,attribute.ref=assertion.ref,attribute.environment=assertion.environment" \
  --attribute-condition="assertion.repository == '$REPOSITORY' && assertion.ref == 'refs/heads/main' && assertion.environment == 'production'" \
  --project="$PROJECT_ID"
gcloud iam service-accounts add-iam-policy-binding "$SA_EMAIL" \
  --role=roles/iam.workloadIdentityUser \
  --member="principalSet://iam.googleapis.com/projects/$PROJECT_NUMBER/locations/global/workloadIdentityPools/$POOL_ID/attribute.repository/$REPOSITORY" \
  --project="$PROJECT_ID"
gcloud projects add-iam-policy-binding "$PROJECT_ID" \
  --member="serviceAccount:$SA_EMAIL" --role=roles/compute.viewer
gcloud projects add-iam-policy-binding "$PROJECT_ID" \
  --member="serviceAccount:$SA_EMAIL" \
  --role=roles/iap.tunnelResourceAccessor
gcloud compute instances add-iam-policy-binding "$INSTANCE" --zone="$ZONE" \
  --project="$PROJECT_ID" --member="serviceAccount:$SA_EMAIL" \
  --role=roles/compute.osAdminLogin
VM_SERVICE_ACCOUNT="$(gcloud compute instances describe "$INSTANCE" --zone="$ZONE" \
  --project="$PROJECT_ID" --format='value(serviceAccounts[0].email)')"
if [[ -n "$VM_SERVICE_ACCOUNT" ]]; then
  gcloud iam service-accounts add-iam-policy-binding "$VM_SERVICE_ACCOUNT" \
    --project="$PROJECT_ID" --member="serviceAccount:$SA_EMAIL" \
    --role=roles/iam.serviceAccountUser
fi
gcloud compute instances add-metadata "$INSTANCE" --zone="$ZONE" \
  --project="$PROJECT_ID" --metadata=enable-oslogin=TRUE

echo "GCP_WIF_PROVIDER=projects/$PROJECT_NUMBER/locations/global/workloadIdentityPools/$POOL_ID/providers/$PROVIDER_ID"
echo "GCP_DEPLOY_SERVICE_ACCOUNT=$SA_EMAIL"
```

Set the two printed values as GitHub environment variables along with the other deployment values. These commands create the identity resources once; for another VM, grant the two instance roles and enable OS Login on that VM as well. Require approval for the `production` environment if you want to gate releases.

After DNS points to the VM and ports 80/443 are open, push to `main` or run **Build and deploy** from the Actions tab. To move to another VM, prepare it with the same OS Login and firewall setup, then update `GCE_INSTANCE` and `GCE_ZONE`.

Swagger is intentionally not exposed through Caddy. To use it administratively, tunnel the private API port with `gcloud compute ssh` and open `http://localhost:5090/swagger`.
