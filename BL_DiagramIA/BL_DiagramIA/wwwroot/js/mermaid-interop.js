window.renderMermaid = async (elementId, code) => {
    const element = document.getElementById(elementId);
    if (!element) return;

    if (typeof mermaid === 'undefined') {
        element.innerHTML = '<div class="alert alert-danger">Erreur : mermaid.min.js non chargé.</div>';
        return;
    }

    mermaid.initialize({ startOnLoad: false, theme: 'default' });

    try {
        const { svg } = await mermaid.render('mermaid-svg-' + Date.now(), code);
        element.innerHTML = svg;
    } catch (error) {
        element.innerHTML = '<div class="alert alert-danger">Syntaxe Mermaid invalide : ' + error.message + '</div>';
    }
};

window.downloadSvg = (containerId, filename) => {
    const container = document.getElementById(containerId);
    const svgElement = container ? container.querySelector('svg') : null;
    if (!svgElement) {
        alert('Aucun diagramme à exporter.');
        return;
    }

    const svgData = new XMLSerializer().serializeToString(svgElement);
    const blob = new Blob([svgData], { type: 'image/svg+xml;charset=utf-8' });
    const url = URL.createObjectURL(blob);

    const link = document.createElement('a');
    link.href = url;
    link.download = filename || 'diagramme.svg';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);
};

window.downloadPng = (containerId, filename) => {
    const container = document.getElementById(containerId);
    const svgElement = container ? container.querySelector('svg') : null;
    if (!svgElement) {
        alert('Aucun diagramme à exporter.');
        return;
    }

    const bbox = svgElement.getBoundingClientRect();
    const width = bbox.width || 800;
    const height = bbox.height || 600;

    const scale = 2;
    const canvas = document.createElement('canvas');
    canvas.width = width * scale;
    canvas.height = height * scale;
    const ctx = canvas.getContext('2d');

    ctx.fillStyle = '#ffffff';
    ctx.fillRect(0, 0, canvas.width, canvas.height);
    ctx.scale(scale, scale);

    const svgData = new XMLSerializer().serializeToString(svgElement);
    const svgBase64 = 'data:image/svg+xml;base64,' + btoa(unescape(encodeURIComponent(svgData)));

    const img = new Image();
    img.onload = () => {
        ctx.drawImage(img, 0, 0, width, height);
        const pngUrl = canvas.toDataURL('image/png');

        const link = document.createElement('a');
        link.href = pngUrl;
        link.download = filename || 'diagramme.png';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    };
    img.src = svgBase64;
};
