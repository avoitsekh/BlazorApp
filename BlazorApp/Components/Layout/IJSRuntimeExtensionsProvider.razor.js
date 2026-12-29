function downloadFileFromBytes(fileName, bytes, contentType) {
	const blob = new Blob([bytes], { type: contentType });
	const url = URL.createObjectURL(blob);
	const anchor = document.createElement('a');
	anchor.href = url;
	anchor.download = fileName;
	anchor.click();
	anchor.remove();
	URL.revokeObjectURL(url);
}

async function downloadFileFromStream(fileName, streamRef, contentType) {
	const bytes = await streamRef.arrayBuffer();
	const blob = new Blob([bytes], { type: contentType });
	const url = URL.createObjectURL(blob);
	const anchor = document.createElement('a');
	anchor.href = url;
	anchor.download = fileName;
	anchor.click();
	anchor.remove();
	URL.revokeObjectURL(url);
}

function downloadFileFromUrl(fileName, url) {
	const anchor = document.createElement('a');
	anchor.href = url;
	anchor.download = fileName;
	anchor.target = '_blank';
	anchor.click();
	anchor.remove();
}

async function copyToClipboard(bytes, contentType) {
	const blob = new Blob([bytes], { type: contentType });
	const clip = new ClipboardItem({ [contentType]: blob });
	await navigator.clipboard.write([clip]);
}

function getBrowserTimeZone() {
	const options = Intl.DateTimeFormat().resolvedOptions();
	return options.timeZone;
}
