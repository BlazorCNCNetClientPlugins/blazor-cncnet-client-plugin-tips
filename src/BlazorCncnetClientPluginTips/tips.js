/* 主菜单小贴士覆盖层：由宿主以 <script defer> 注入；DOM 挂到 document.body。
   与其它插件互不干扰：全局对象 tipsUi、样式类 tp-tips。 */
(function () {
    'use strict';
    if (window.tipsUi) return;

    var box = null;
    var textEl = null;
    var timer = null;
    var items = [];
    var index = 0;

    window.addEventListener('error', function (e) {
        var t = e.target;
        if (t && t.tagName === 'SCRIPT')
            window.__tipsErr = 'script load failed: ' + (t.src || '');
        else
            window.__tipsErr = (e.message || 'error') + ' @' + (e.filename || '') + ':' + (e.lineno || 0);
    }, true);

    function ensureBox() {
        if (box && document.body.contains(box)) return box;
        box = document.createElement('div');
        box.className = 'tp-tips';
        box.innerHTML = '<span class="tp-tips-ic">◆</span><span class="tp-tips-tx"></span>';
        document.body.appendChild(box);
        textEl = box.querySelector('.tp-tips-tx');
        return box;
    }

    function stop() {
        if (timer) {
            window.clearInterval(timer);
            timer = null;
        }
    }

    function render() {
        if (!textEl || items.length === 0) return;
        textEl.textContent = items[index % items.length];
        index = (index + 1) % items.length;
    }

    function showTips(list, intervalMs) {
        stop();

        try {
            items = typeof list === 'string' ? JSON.parse(list) : (list || []);
        } catch (e) {
            items = [];
        }

        items = (items || []).filter(function (t) {
            return t && String(t).trim().length > 0;
        });

        if (items.length === 0) {
            hideTips();
            return;
        }

        ensureBox().style.display = 'flex';
        index = 0;
        render();

        var delay = intervalMs > 0 ? intervalMs : 5000;
        if (items.length > 1)
            timer = window.setInterval(render, delay);
    }

    function hideTips() {
        stop();
        if (box) box.style.display = 'none';
    }

    window.tipsUi = {
        ping: function () { return true; },
        showTips: showTips,
        hideTips: hideTips,
        lastError: function () { return window.__tipsErr || ''; }
    };
})();
