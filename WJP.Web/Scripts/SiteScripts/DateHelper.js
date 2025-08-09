let DateHelper = {
    GetLocalDateNow: function () {
        const locales = "en-US";
        var localNow = new Date();
        return localNow.toLocaleString(locales);
    }
}