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
    getSavedRoomCode: () =>
        sessionStorage.getItem("liargame.roomCode") ?? localStorage.getItem("liargame.roomCode"),
    getSession: () => {
        const token = sessionStorage.getItem("liargame.token");
        const name = localStorage.getItem("liargame.name") ?? sessionStorage.getItem("liargame.name");
        const roomCode = sessionStorage.getItem("liargame.roomCode") ?? localStorage.getItem("liargame.roomCode");
        return token && name && roomCode ? { roomCode, token, name } : null;
    },
    saveSession: (roomCode, token, name) => {
        sessionStorage.setItem("liargame.token", token);
        sessionStorage.setItem("liargame.name", name);
        sessionStorage.setItem("liargame.roomCode", roomCode);
        localStorage.setItem("liargame.name", name);
        localStorage.setItem("liargame.roomCode", roomCode);
    },
    clearSessionToken: () => {
        sessionStorage.removeItem("liargame.token");
    },
    clearSession: () => {
        sessionStorage.removeItem("liargame.token");
        sessionStorage.removeItem("liargame.name");
        sessionStorage.removeItem("liargame.roomCode");
        localStorage.removeItem("liargame.name");
        localStorage.removeItem("liargame.roomCode");
    },
    copyText: text => navigator.clipboard.writeText(text),
    confirmLeave: (roundInProgress) => window.confirm(
        roundInProgress
            ? "Leaving will end this round for everyone. Leave the game?"
            : "Leave the game?"
    )
};
