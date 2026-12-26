window.liarGame = {
    getDeviceId: () => {
        const key = "liargame.deviceId";
        let deviceId = localStorage.getItem(key);
        if (!deviceId) {
            const bytes = crypto.getRandomValues(new Uint8Array(16));
            deviceId = Array.from(bytes, value => value.toString(16).padStart(2, "0")).join("");
            localStorage.setItem(key, deviceId);
        }
        return deviceId;
    },
    getSavedName: () =>
        localStorage.getItem("liargame.name") ?? sessionStorage.getItem("liargame.name"),
    getSession: () => {
        const token = sessionStorage.getItem("liargame.token");
        const name = localStorage.getItem("liargame.name") ?? sessionStorage.getItem("liargame.name");
        return token && name ? { token, name } : null;
    },
    saveSession: (token, name) => {
        sessionStorage.setItem("liargame.token", token);
        sessionStorage.setItem("liargame.name", name);
        localStorage.setItem("liargame.name", name);
    },
    clearSessionToken: () => {
        sessionStorage.removeItem("liargame.token");
    },
    clearSession: () => {
        sessionStorage.removeItem("liargame.token");
        sessionStorage.removeItem("liargame.name");
        localStorage.removeItem("liargame.name");
    },
    confirmLeave: (roundInProgress) => window.confirm(
        roundInProgress
            ? "Leaving will end this round for everyone. Leave the game?"
            : "Leave the game?"
    )
};
