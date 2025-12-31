console.log("Scripts Loaded!");
window.onload = function () {
    let tagLine;
    let rnd = Math.floor(Math.random() * 8) + 1;
    switch (rnd) {
        case 1:
            tagLine = "Built for the Road, Priced for Your Wallet!";
            break;
        case 2:
            tagLine = "Heavy-Duty Trucks, Light-Duty Prices!";
            break;
        case 3:
            tagLine = "Built Tough, Priced Right!";
            break;
        case 4:
            tagLine = "Powerful Trucks, Unbeatable Prices!";
            break;
        case 5:
            tagLine = "Drive More, Spend Less!";
            break;
        case 6:
            tagLine = "Big Trucks, Bigger Savings!";
            break;
        case 7:
            tagLine = "While Our Competition Stalls We Deliver!";
            break;
        case 8:
            tagLine = "Come Experience An Easy, Enjoyable, and Unforgettable Service with Us!";
            break;
    }
    document.getElementById('Tagline').textContent = tagLine;
};
function isStylesheetLoaded(href) {
    return Array.from(document.styleSheets).some(sheet => sheet.href && sheet.href.includes(href));
}

// Usage:
if (isStylesheetLoaded("site.Index.less")) {
    console.log("Styles are loaded!");
} else {
    console.log("Styles are NOT loaded!");
}