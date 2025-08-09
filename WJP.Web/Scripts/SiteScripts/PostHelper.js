let Post = {
    GenerateShortURL: function (title) {
        var normalized = title.normalize('NFD').replace(/[\u0300-\u036f]/g, "").replace(/\u0142/g, "l");
        var withoutSpecialChars = normalized.replace(/[^a-zA-Z ]/g, "");
        var trimmed = withoutSpecialChars.trim();
        var dashedResult = trimmed.split(' ').join('-');
        var length = dashedResult.length;
        if (dashedResult[length - 1] === '-') {
            dashedResult = dashedResult.substring(0, length - 1);
        }
        return dashedResult.toLowerCase();
    },

    Add: function (attribute) {
        $(attribute).click();
    }
}