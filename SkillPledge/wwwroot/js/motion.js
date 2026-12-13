// SkillPledge – motion layer (vanilla JavaScript, no libraries)
// Header that hides on scroll, scroll progress, reveals, split headlines, manifesto words,
// count-ups, growing progress bars, footer wordmark, custom cursor, magnetic buttons,
// carousel and the full-screen phone menu. Everything respects "reduce motion".
(() => {
    'use strict';

    const root = document.documentElement;
    const reduceMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const hasObserver = 'IntersectionObserver' in window;
    // When the intro plays, start the first animations after it slid away
    const introDelay = root.classList.contains('sp-show-intro') ? 1250 : 0;
    const pageStart = performance.now();

    // Run a callback when an element scrolls into view (once)
    const onceInView = (elements, callback, options = { threshold: 0.15, rootMargin: '0px 0px -8% 0px' }) => {
        if (!elements.length) {
            return;
        }
        if (!hasObserver || reduceMotion) {
            elements.forEach((element) => callback(element, 0));
            return;
        }
        const observer = new IntersectionObserver((entries) => {
            const visible = entries.filter((entry) => entry.isIntersecting);
            visible.forEach((entry, index) => {
                observer.unobserve(entry.target);
                const wait = Math.max(0, introDelay - (performance.now() - pageStart));
                window.setTimeout(() => callback(entry.target, index), wait);
            });
        }, options);
        elements.forEach((element) => observer.observe(element));
    };

    // ---------- Active link in the menu ----------
    const path = window.location.pathname.toLowerCase();
    document.querySelectorAll('.sp-nav .navbar-nav .nav-link').forEach((link) => {
        const href = (link.getAttribute('href') || '').toLowerCase();
        const isHome = href === '/' || href === '/home' || href === '/home/index';
        if ((isHome && (path === '/' || path.startsWith('/home/index'))) || (!isHome && href.length > 1 && path.startsWith(href))) {
            link.classList.add('active');
            link.setAttribute('aria-current', 'page');
        }
    });

    // ---------- Header hides while scrolling down, scroll progress line ----------
    const header = document.querySelector('[data-hide-on-scroll]');
    let lastY = window.scrollY;
    let ticking = false;

    const onScroll = () => {
        const y = window.scrollY;
        if (header) {
            header.classList.toggle('is-scrolled', y > 10);
            const menuOpen = root.classList.contains('sp-menu-open');
            if (!menuOpen && y > 160 && y > lastY + 4) {
                header.classList.add('is-hidden');
            } else if (y < lastY - 4 || y < 160) {
                header.classList.remove('is-hidden');
            }
        }
        const max = document.documentElement.scrollHeight - window.innerHeight;
        root.style.setProperty('--sp-scroll', max > 0 ? (y / max).toFixed(4) : '0');
        lastY = y;
        ticking = false;
    };

    window.addEventListener('scroll', () => {
        if (!ticking) {
            ticking = true;
            window.requestAnimationFrame(onScroll);
        }
    }, { passive: true });
    onScroll();

    // ---------- Split headlines into words that rise from a mask ----------
    const splitWords = (element) => {
        let index = 0;
        const walk = (node) => {
            [...node.childNodes].forEach((child) => {
                if (child.nodeType === Node.TEXT_NODE) {
                    const parts = child.textContent.split(/(\s+)/);
                    const fragment = document.createDocumentFragment();
                    parts.forEach((part) => {
                        if (!part) {
                            return;
                        }
                        if (/^\s+$/.test(part)) {
                            fragment.appendChild(document.createTextNode(' '));
                            return;
                        }
                        const outer = document.createElement('span');
                        outer.className = 'sp-word';
                        const inner = document.createElement('span');
                        inner.textContent = part;
                        inner.style.setProperty('--sp-delay', `${index * 70}ms`);
                        index++;
                        outer.appendChild(inner);
                        fragment.appendChild(outer);
                    });
                    child.replaceWith(fragment);
                } else if (child.nodeType === Node.ELEMENT_NODE && child.tagName !== 'BR') {
                    walk(child);
                }
            });
        };
        walk(element);
    };

    const splitTargets = [...document.querySelectorAll('[data-split]')];
    if (!reduceMotion) {
        splitTargets.forEach(splitWords);
    }
    onceInView(splitTargets, (element) => element.classList.add('is-in'), { threshold: 0.2 });

    // ---------- Reveal blocks, staggered when several appear together ----------
    onceInView([...document.querySelectorAll('[data-reveal]')], (element, index) => {
        element.style.setProperty('--sp-delay', `${Math.min(index, 6) * 80}ms`);
        element.classList.add('is-in');
    });

    // ---------- Count-up numbers ----------
    const countUp = (element) => {
        const target = parseInt(element.textContent.replace(/[^\d]/g, ''), 10);
        if (Number.isNaN(target) || target === 0 || reduceMotion) {
            return;
        }
        const duration = 1400;
        const start = performance.now();
        const step = (now) => {
            const t = Math.min(1, (now - start) / duration);
            const eased = 1 - Math.pow(2, -10 * t);
            element.textContent = Math.round(target * (t === 1 ? 1 : eased)).toString();
            if (t < 1) {
                window.requestAnimationFrame(step);
            }
        };
        element.textContent = '0';
        window.requestAnimationFrame(step);
    };
    onceInView([...document.querySelectorAll('[data-count-up]')], countUp, { threshold: 0.5 });

    // ---------- Progress bars grow from 0 when they scroll in ----------
    if (hasObserver && !reduceMotion) {
        const bars = [...document.querySelectorAll('.progress-bar')]
            .filter((bar) => bar.style.width && !bar.closest('[data-project-preview]'));
        bars.forEach((bar) => {
            bar.dataset.width = bar.style.width;
            bar.style.width = '0%';
        });
        onceInView(bars, (bar) => {
            window.requestAnimationFrame(() => { bar.style.width = bar.dataset.width; });
        }, { threshold: 0.3 });
    }

    // ---------- Manifesto: words light up with the scroll position ----------
    document.querySelectorAll('[data-scroll-words]').forEach((block) => {
        const words = block.textContent.trim().split(/\s+/);
        block.textContent = '';
        const spans = words.map((word, i) => {
            const span = document.createElement('span');
            span.className = 'sp-sw';
            span.textContent = word;
            block.appendChild(span);
            if (i < words.length - 1) {
                block.appendChild(document.createTextNode(' '));
            }
            return span;
        });

        if (reduceMotion) {
            spans.forEach((span) => span.classList.add('is-lit'));
            return;
        }

        const update = () => {
            const rect = block.getBoundingClientRect();
            const vh = window.innerHeight;
            const progress = Math.min(1, Math.max(0, (vh * 0.85 - rect.top) / (rect.height + vh * 0.35)));
            const lit = Math.round(progress * spans.length);
            spans.forEach((span, i) => span.classList.toggle('is-lit', i < lit));
        };
        window.addEventListener('scroll', () => window.requestAnimationFrame(update), { passive: true });
        window.addEventListener('resize', update);
        update();
    });

    // ---------- Giant footer wordmark: letters rise one after the other ----------
    const footerWord = document.querySelector('[data-footer-word]');
    if (footerWord) {
        const inner = footerWord.querySelector('.sp-footer-word-inner');
        [...inner.children].forEach((letter, i) => letter.style.setProperty('--i', i.toString()));

        // Fit the word exactly to the available width
        const fit = () => {
            footerWord.style.fontSize = '';
            const available = footerWord.clientWidth;
            const current = parseFloat(window.getComputedStyle(footerWord).fontSize);
            const width = inner.getBoundingClientRect().width;
            if (available > 0 && width > 0) {
                footerWord.style.fontSize = `${Math.floor(current * (available / width) * 0.99)}px`;
            }
        };
        fit();
        window.addEventListener('resize', fit);
        if (document.fonts && document.fonts.ready) {
            document.fonts.ready.then(fit);
        }

        onceInView([footerWord], (element) => element.classList.add('is-in'), { threshold: 0.3 });
    }

    // ---------- Custom cursor: dot + ring, label on cards ----------
    const cursor = document.querySelector('.sp-cursor');
    const finePointer = window.matchMedia('(pointer: fine)').matches;
    if (cursor && finePointer && !reduceMotion) {
        root.classList.add('sp-has-cursor');
        const dot = cursor.querySelector('.sp-cursor-dot');
        const ring = cursor.querySelector('.sp-cursor-ring');
        const label = cursor.querySelector('.sp-cursor-label');
        let mouseX = -100;
        let mouseY = -100;
        let ringX = -100;
        let ringY = -100;

        window.addEventListener('pointermove', (event) => {
            if (event.pointerType !== 'mouse') {
                return;
            }
            mouseX = event.clientX;
            mouseY = event.clientY;
            dot.style.transform = `translate3d(${mouseX}px, ${mouseY}px, 0)`;
            cursor.classList.remove('is-hidden');
        }, { passive: true });

        document.addEventListener('mouseleave', () => cursor.classList.add('is-hidden'));

        document.addEventListener('mouseover', (event) => {
            const target = event.target instanceof Element ? event.target : null;
            if (!target) {
                return;
            }
            const control = target.closest('button, input, select, textarea, label, summary, .sp-user-link, .sp-save-btn, [role="button"]');
            const labelled = !control && target.closest('[data-cursor]');
            const link = control || target.closest('a');
            cursor.classList.toggle('is-label', Boolean(labelled));
            cursor.classList.toggle('is-link', Boolean(link) && !labelled);
            label.textContent = labelled ? labelled.getAttribute('data-cursor') : '';
        });

        const follow = () => {
            ringX += (mouseX - ringX) * 0.18;
            ringY += (mouseY - ringY) * 0.18;
            ring.style.transform = `translate3d(${ringX}px, ${ringY}px, 0)`;
            window.requestAnimationFrame(follow);
        };
        window.requestAnimationFrame(follow);
    }

    // ---------- Magnetic buttons: they lean towards the mouse ----------
    if (finePointer && !reduceMotion) {
        document.querySelectorAll('[data-magnetic]').forEach((element) => {
            element.addEventListener('pointermove', (event) => {
                const rect = element.getBoundingClientRect();
                const x = event.clientX - rect.left - rect.width / 2;
                const y = event.clientY - rect.top - rect.height / 2;
                element.style.translate = `${(x * 0.25).toFixed(1)}px ${(y * 0.35).toFixed(1)}px`;
            });
            element.addEventListener('pointerleave', () => {
                element.style.translate = '0 0';
            });
            element.style.transition = 'translate 0.35s cubic-bezier(0.16, 1, 0.3, 1), background-color 0.2s, color 0.2s, border-color 0.2s';
        });
    }

    // ---------- Carousel: arrow buttons and drag with the mouse ----------
    const scrollCarousel = (selector, direction) => {
        const track = document.querySelector(selector);
        if (!track) {
            return;
        }
        const item = track.querySelector('.sp-carousel-item');
        const distance = item ? item.getBoundingClientRect().width + 24 : track.clientWidth * 0.8;
        track.scrollBy({ left: direction * distance, behavior: reduceMotion ? 'auto' : 'smooth' });
    };
    document.querySelectorAll('[data-carousel-prev]').forEach((button) => {
        button.addEventListener('click', () => scrollCarousel(button.dataset.carouselPrev, -1));
    });
    document.querySelectorAll('[data-carousel-next]').forEach((button) => {
        button.addEventListener('click', () => scrollCarousel(button.dataset.carouselNext, 1));
    });

    document.querySelectorAll('.sp-carousel').forEach((track) => {
        let down = false;
        let startX = 0;
        let startScroll = 0;
        let moved = false;

        track.addEventListener('pointerdown', (event) => {
            if (event.pointerType !== 'mouse' || event.button !== 0 || event.target.closest('button, form')) {
                return;
            }
            down = true;
            moved = false;
            startX = event.clientX;
            startScroll = track.scrollLeft;
        });
        window.addEventListener('pointermove', (event) => {
            if (!down) {
                return;
            }
            const dx = event.clientX - startX;
            if (Math.abs(dx) > 5) {
                moved = true;
                track.classList.add('is-dragging');
            }
            track.scrollLeft = startScroll - dx;
        });
        window.addEventListener('pointerup', () => {
            down = false;
            track.classList.remove('is-dragging');
        });
        // A drag should not open the card that was under the mouse
        track.addEventListener('click', (event) => {
            if (moved) {
                event.preventDefault();
                event.stopPropagation();
                moved = false;
            }
        }, true);
        track.addEventListener('keydown', (event) => {
            if (event.key === 'ArrowRight') {
                scrollCarousel(`#${track.id}`, 1);
            } else if (event.key === 'ArrowLeft') {
                scrollCarousel(`#${track.id}`, -1);
            }
        });
    });

    // ---------- Phone menu: lock the page while the full-screen menu is open ----------
    const menu = document.getElementById('sp-menu');
    if (menu) {
        menu.addEventListener('show.bs.collapse', () => root.classList.add('sp-menu-open'));
        menu.addEventListener('hide.bs.collapse', () => root.classList.remove('sp-menu-open'));
    }
})();
