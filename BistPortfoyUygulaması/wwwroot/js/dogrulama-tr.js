
$.validator.methods.number = function (value, element) {
    return this.optional(element) || /^-?(?:\d+|\d{1,3}(?:\.\d{3})+)(?:,\d+)?$/.test(value);
};
$.validator.methods.range = function (value, element, param) {
    var temizDeger = parseFloat(String(value).replace(/\./g, "").replace(",", "."));
    var min = parseFloat(String(param[0]).replace(/\./g, "").replace(",", "."));
    var max = parseFloat(String(param[1]).replace(/\./g, "").replace(",", "."));

    return this.optional(element) || (temizDeger >= min && temizDeger <= max);
};