function registerTabCloseHandler(dotNetHelper) {
	window.addEventListener("beforeunload", tabClosing);
	_dotNetHelper = dotNetHelper;
}

function unRegisterTabCloseHandler(dotNetHelper) {
	window.removeEventListener("beforeunload", tabClosing);
	_dotNetHelper = null;
}

var _dotNetHelper;

function tabClosing(event) {
	_dotNetHelper.invokeMethodAsync("OnBrowserTabClosing");
}

function scrollToBottom(elementId, scrollBehavior = 'instant') {
	const el = document.getElementById(elementId);
	if (el) {
		el.scrollTo({
			top: el.scrollHeight,
			behavior: scrollBehavior,
		});
	}
}
