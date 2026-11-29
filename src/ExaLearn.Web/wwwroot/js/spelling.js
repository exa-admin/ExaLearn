window.exalearnSpelling = {
    speak(word) {
        if (!window.speechSynthesis || !window.SpeechSynthesisUtterance) return false;
        const synth = window.speechSynthesis;
        const utterance = new SpeechSynthesisUtterance(word);
        utterance.lang = "en-GB";
        utterance.rate = 0.85;
        synth.cancel();
        return new Promise(resolve => {
            const timeout = setTimeout(() => resolve(false), 4000);
            function finish(played) {
                clearTimeout(timeout);
                resolve(played);
            }
            utterance.onstart = () => finish(true);
            utterance.onerror = event => finish(event.error === "interrupted" || event.error === "canceled");
            synth.speak(utterance);
        });
    }
};
