// ---------- Theme toggle (rangeen band ke saath) ----------
(function () {
    var root = document.documentElement;
    var btn = document.getElementById('themeToggle');
    var band = document.getElementById('sweepBand');
    if (!btn || !band) return;

    function apply(t) {
        root.setAttribute('data-theme', t);
        root.style.colorScheme = t;
        try { localStorage.setItem('theme', t); } catch (e) { }
    }

    btn.addEventListener('click', function () {
        var next = root.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
        var reduce = matchMedia('(prefers-reduced-motion: reduce)').matches;

        if (!document.startViewTransition || reduce || root.hasAttribute('data-sweeping')) {
            apply(next);
            return;
        }

        root.setAttribute('data-sweep', next);
        root.setAttribute('data-sweeping', '');
        band.style.display = 'block';

        var vt = document.startViewTransition(function () { apply(next); });

        vt.ready.then(function () {
            var o = { duration: 1600, easing: 'cubic-bezier(.45,.05,.25,1)', fill: 'forwards' };
            root.animate(
                { clipPath: ['inset(0 0 100% 0)', 'inset(0 0 -44% 0)'] },
                Object.assign({ pseudoElement: '::view-transition-new(root)' }, o)
            );
            root.animate(
                { transform: ['translateY(-44vh)', 'translateY(100vh)'] },
                Object.assign({ pseudoElement: '::view-transition-group(sweep-band)' }, o)
            );
        }).catch(function () { });

        vt.finished.finally(function () {
            band.style.display = 'none';
            root.removeAttribute('data-sweeping');
            root.removeAttribute('data-sweep');
        });
    });
})();

// ---------- Liquid-glass jaisa hover: wobbly spring swell + pointer ki roshni ----------
(function () {
    if (matchMedia('(prefers-reduced-motion: reduce)').matches) return;

    var HOVER = 1.04, PRESS = 1.08, MAX_GROW_PX = 12;
    var HX = { w: 17, z: 0.42 }, HY = { w: 12, z: 0.34 }, PR = { w: 16, z: 0.6 };

    document.querySelectorAll('.dash-card, .dash-bar, .dash-foot, .dash-icon, .dash-pill, .dash-nav a')
        .forEach(function (el) {
            el.classList.add('dash-lit');
            var o = { el: el, x: 1, vx: 0, y: 1, vy: 0, lit: 0, r: 150, hov: false, down: false, t: 0, raf: 0 };

            el.addEventListener('pointerenter', function (e) { o.hov = true; move(o, e); go(o); });
            el.addEventListener('pointerleave', function () { o.hov = false; o.down = false; go(o); });
            el.addEventListener('pointerdown', function (e) { o.down = true; move(o, e); go(o); });
            el.addEventListener('pointerup', function () { o.down = false; go(o); });
            el.addEventListener('pointercancel', function () { o.down = false; go(o); });
            el.addEventListener('pointermove', function (e) { move(o, e); });
        });

    function move(o, e) {
        var r = o.el.getBoundingClientRect();
        o.el.style.setProperty('--mx', (e.clientX - r.left).toFixed(0) + 'px');
        o.el.style.setProperty('--my', (e.clientY - r.top).toFixed(0) + 'px');
    }

    function spring(pos, vel, target, sp, dt) {
        var a = -2 * sp.z * sp.w * vel - sp.w * sp.w * (pos - target);
        vel += a * dt;
        return [pos + vel * dt, vel];
    }

    function go(o) {
        if (o.raf) return;
        o.t = performance.now();
        o.raf = requestAnimationFrame(function f(now) { tick(o, now, f); });
    }

    function tick(o, now, f) {
        var dt = Math.min((now - o.t) / 1000, 1 / 30);
        o.t = now;

        var w = o.el.offsetWidth || 1, h = o.el.offsetHeight || 1;
        var capX = 1 + MAX_GROW_PX / w, capY = 1 + MAX_GROW_PX / h;
        var tx = o.down ? Math.min(PRESS, capX) : o.hov ? Math.min(HOVER, capX) : 1;
        var ty = o.down ? Math.min(PRESS, capY) : o.hov ? Math.min(HOVER, capY) : 1;

        for (var i = 0; i < 2; i++) {
            var sx = spring(o.x, o.vx, tx, o.down ? PR : HX, dt / 2); o.x = sx[0]; o.vx = sx[1];
            var sy = spring(o.y, o.vy, ty, o.down ? PR : HY, dt / 2); o.y = sy[0]; o.vy = sy[1];
        }

        var tl = o.hov || o.down ? 1 : 0, tr = o.down ? 230 : 150;
        var k = 1 - Math.exp(-dt * 14);
        o.lit += (tl - o.lit) * k;
        o.r += (tr - o.r) * k;

        o.el.style.setProperty('scale', o.x.toFixed(4) + ' ' + o.y.toFixed(4));
        o.el.style.setProperty('--lit', o.lit.toFixed(3));
        o.el.style.setProperty('--r', o.r.toFixed(0) + 'px');

        var rest = Math.abs(o.x - tx) < 0.0005 && Math.abs(o.y - ty) < 0.0005 &&
            Math.abs(o.vx) < 0.01 && Math.abs(o.vy) < 0.01 && Math.abs(o.lit - tl) < 0.01;
        if (rest) { o.raf = 0; o.el.style.removeProperty('scale'); return; }
        o.raf = requestAnimationFrame(f);
    }
})();