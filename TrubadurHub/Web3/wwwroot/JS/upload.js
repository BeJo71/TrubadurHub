window.uploadFileFromStream = async function (streamRef, fileName, contentType, endpoint) {
    const arrayBuffer = await streamRef.arrayBuffer();
    const blob = new Blob([arrayBuffer], { type: contentType });

    const form = new FormData();
    form.append("file", blob, fileName);

    const resp = await fetch(endpoint, {
        method: "POST",
        body: form,
        credentials: "include" // skicka auth-cookie
    });

    const text = await resp.text();

    if (!resp.ok) {
        throw new Error(text);
    }

    try {
        return JSON.parse(text);
    } catch {
        throw new Error("Upload gav inte JSON. Första tecken: " + text.slice(0, 20));
    }
};
