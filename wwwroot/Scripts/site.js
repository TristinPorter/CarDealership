console.log("Loaded Layout!");

// Reusable function to fetch content
function fetchContent(url) {
    return fetch(url)
        .then(response => response.text())
        .catch(error => {
            console.error(`Error loading content from ${url}:`, error);
            return `<p>Error loading content.</p>`; // Fallback content
        });
}

// Reusable function to create a Shadow DOM element and attach content with styles
function createShadowElement(url, stylePaths, element) {
    const shadow = element.attachShadow({ mode: 'open' });

    // Append multiple external stylesheets
    stylePaths.forEach(stylePath => {
        const link = document.createElement('link');
        link.rel = 'stylesheet';
        link.href = stylePath;
        shadow.appendChild(link);
    });

    // Fetch the content and append it
    fetchContent(url).then(data => {
        const contentWrapper = document.createElement('div');
        contentWrapper.innerHTML = data;
        shadow.appendChild(contentWrapper); // Attach content after the stylesheets
    });
}

// Custom element for Footer
class ContentFooter extends HTMLElement {
    constructor() {
        super();
        createShadowElement(
            'Assets/Content.Footer.html',
            ['Styles/site.Footer.less', 'https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css'], // Support for two stylesheets
            this
        );
    }
}
customElements.define('content-footer', ContentFooter);

// Custom element for Navbar
class ContentNavbar extends HTMLElement {
    constructor() {
        super();
        createShadowElement(
            'Assets/Content.Navbar.html',
            ['Styles/site.Navbar.less'], // Single stylesheet
            this
        );
    }
}
customElements.define('content-navbar', ContentNavbar);
