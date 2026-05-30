async function downloadQr() {
    const zip = new JSZip();
    const images = document.querySelectorAll('.QrImg');

    for (let i = 0; i < images.length; i++) {
        const img = images[i];
        const response = await fetch(img.src);
        const blob = await response.blob();
        const arrayBuffer = await blob.arrayBuffer();
        zip.file(`qr_code_${i + 1}.png`, arrayBuffer);
    }

    // Generate the zip file and trigger download
    zip.generateAsync({ type: "blob" }).then(content => {
        const a = document.createElement('a');
        const url = URL.createObjectURL(content);
        a.href = url;
        a.download = "qr_codes.zip";
        a.click();
    });
}