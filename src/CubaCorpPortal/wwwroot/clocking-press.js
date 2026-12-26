// The one piece of state this browser holds: the press key of R003.
//
// One press, one key. The pressId is generated here, once per press, posted with the form
// and carried unchanged across every retry until the press is confirmed or five minutes
// elapse (UC-001 A1, R003, INT-001). The server mints none: a key minted there would make
// every replay of the same press a second press.
//
// Nothing else is held in the browser - no directory result, no news list, no clocking
// history (Scope Statement: the clocking retry is the only offline behaviour).
(function () {
    "use strict";

    var KEY = "cuba-portal-clocking-press";
    var WINDOW_MS = 5 * 60 * 1000;

    var form = document.getElementById("clocking-press-form");
    if (!form) { return; }

    var idField = document.getElementById("clocking-press-id");
    var stateLine = document.getElementById("clocking-press-state");

    function readHeld() {
        try {
            var raw = window.sessionStorage.getItem(KEY);
            return raw ? JSON.parse(raw) : null;
        } catch (e) {
            return null;
        }
    }

    function hold(pressId, at) {
        try {
            window.sessionStorage.setItem(KEY, JSON.stringify({ pressId: pressId, at: at }));
        } catch (e) { /* storage refused: the press still carries one key for this page */ }
    }

    function release() {
        try {
            window.sessionStorage.removeItem(KEY);
        } catch (e) { /* nothing held */ }
    }

    function newKey() {
        if (window.crypto && typeof window.crypto.randomUUID === "function") {
            return window.crypto.randomUUID();
        }
        return "10000000-1000-4000-8000-100000000000".replace(/[018]/g, function (c) {
            return (c ^ (window.crypto.getRandomValues(new Uint8Array(1))[0] & (15 >> (c / 4)))).toString(16);
        });
    }

    function showPending(at) {
        if (!stateLine) { return; }
        var left = Math.max(0, WINDOW_MS - (Date.now() - at));
        var seconds = Math.ceil(left / 1000);
        var minutes = Math.floor(seconds / 60);
        seconds = seconds % 60;
        stateLine.textContent =
            "Your clocking press has not been recorded yet. Retrying - " +
            minutes + " min " + seconds + " s left.";
    }

    // A press held from an earlier attempt is shown as unconfirmed and reused unchanged on
    // the next submit; past five minutes it is abandoned and the button returns.
    var held = readHeld();
    if (held && Date.now() - held.at >= WINDOW_MS) {
        release();
        held = null;
    }
    if (held) {
        idField.value = held.pressId;
        showPending(held.at);
    }

    form.addEventListener("submit", function (event) {
        event.preventDefault();

        var previous = readHeld();
        if (previous && Date.now() - previous.at >= WINDOW_MS) {
            release();
            previous = null;
        }

        // One press, one key: the same pressId across every retry of this press.
        var pressId = previous ? previous.pressId : newKey();
        var at = previous ? previous.at : Date.now();

        hold(pressId, at);
        idField.value = pressId;

        var data = new FormData(form);
        data.set("pressId", pressId);

        var send = function () {
            if (Date.now() - at >= WINDOW_MS) {
                release();
                if (stateLine) {
                    stateLine.textContent =
                        "Not recorded: the five-minute window has elapsed. Press again to send a new press.";
                }
                return;
            }

            showPending(at);

            fetch(form.action, {
                method: "POST",
                body: data,
                credentials: "same-origin"
            }).then(function () {
                // Recorded, or refused by the server: either way the press is settled and
                // the day state is re-read from the recorded day on the reload.
                release();
                window.location.reload();
            }).catch(function () {
                // No response: the press stays held in this browser and the next attempt
                // carries the same pressId unchanged (R003).
                window.setTimeout(send, 3000);
            });
        };

        send();
    });
})();
