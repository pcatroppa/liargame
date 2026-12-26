window.liarGame = {
    getSession: () => {
        const token = sessionStorage.getItem("liargame.token");
        const name = sessionStorage.getItem("liargame.name");
        return token && name ? { token, name } : null;
    },
    saveSession: (token, name) => {
        sessionStorage.setItem("liargame.token", token);
        sessionStorage.setItem("liargame.name", name);
    }
};
