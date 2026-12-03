// Monitors browser tab/window visibility during active trivia questions to prevent external lookups
window.triviaAntiCheat = {
    dotNetHelper: null,
    isMonitoring: false,
    _boundVisibilityHandler: null,

    start: function (dotNetRef) {
        this.dotNetHelper = dotNetRef;
        this.isMonitoring = true;

        if (!this._boundVisibilityHandler) {
            this._boundVisibilityHandler = () => {
                // Only trigger forfeiture when actively monitoring and the page becomes hidden
                if (this.isMonitoring && document.hidden && this.dotNetHelper) {
                    this.isMonitoring = false;
                    this.dotNetHelper.invokeMethodAsync('OnScreenLeftCheatDetected');
                }
            };
            document.addEventListener('visibilitychange', this._boundVisibilityHandler);
        }
    },

    stop: function () {
        this.isMonitoring = false;
    },

    dispose: function () {
        this.isMonitoring = false;
        if (this._boundVisibilityHandler) {
            document.removeEventListener('visibilitychange', this._boundVisibilityHandler);
            this._boundVisibilityHandler = null;
        }
        this.dotNetHelper = null;
    }
};