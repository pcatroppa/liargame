window.liarGame = {
    getSession: () => {
        const token = sessionStorage.getItem("liargame.token");
        const name = sessionStorage.getItem("liargame.name");
        return token && name ? { token, name } : null;
    },
    saveSession: (token, name) => {
        sessionStorage.setItem("liargame.token", token);
        sessionStorage.setItem("liargame.name", name);
    },
    clearSession: () => {
        sessionStorage.removeItem("liargame.token");
        sessionStorage.removeItem("liargame.name");
    },
    confirmLeave: (roundInProgress) => window.confirm(
        roundInProgress
            ? "Leaving will end this round for everyone. Leave the game?"
            : "Leave the game?"
    )
};
