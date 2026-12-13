// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// "Copy link" buttons: copy data-url to the clipboard and show a short confirmation
document.addEventListener('click', async (event) => {
    const button = event.target.closest('.js-copy-link');
    if (!button) {
        return;
    }

    const url = button.dataset.url;
    try {
        await navigator.clipboard.writeText(url);
    } catch {
        // Fallback for browsers without the clipboard API
        const field = document.createElement('textarea');
        field.value = url;
        document.body.appendChild(field);
        field.select();
        document.execCommand('copy');
        field.remove();
    }

    const original = button.textContent;
    button.textContent = 'Link copied ✓';
    setTimeout(() => { button.textContent = original; }, 2000);
});

// Character counter: every textarea/input with data-counter and maxlength shows "12 / 500"
document.querySelectorAll('[data-counter][maxlength]').forEach((field) => {
    const counter = document.createElement('div');
    counter.className = 'sp-counter';
    field.insertAdjacentElement('afterend', counter);

    const update = () => {
        const max = Number(field.getAttribute('maxlength'));
        const length = field.value.length;
        counter.textContent = `${length} / ${max}`;
        counter.classList.toggle('sp-counter-near', length >= max * 0.9);
    };

    field.addEventListener('input', update);
    update();
});

// Light / dark mode toggle, remembered in this browser
(() => {
    const toggle = document.getElementById('sp-theme-toggle');
    if (!toggle) {
        return;
    }

    const root = document.documentElement;
    const showIcon = () => {
        toggle.textContent = root.getAttribute('data-bs-theme') === 'dark' ? '☀️' : '🌙';
    };

    toggle.addEventListener('click', () => {
        const dark = root.getAttribute('data-bs-theme') !== 'dark';
        if (dark) {
            root.setAttribute('data-bs-theme', 'dark');
        } else {
            root.removeAttribute('data-bs-theme');
        }
        try {
            localStorage.setItem('sp-theme', dark ? 'dark' : 'light');
        } catch (e) { }
        showIcon();
    });

    showIcon();
})();

// Live preview of the project card while posting or editing a project
(() => {
    const form = document.querySelector('[data-project-form]');
    const preview = document.querySelector('[data-project-preview]');
    if (!form || !preview) {
        return;
    }

    const field = (name) => form.querySelector(`[data-preview="${name}"]`);
    const part = (name) => preview.querySelector(`[data-preview-${name}]`);

    const title = field('title');
    const description = field('description');
    const category = field('category');
    const deadline = field('deadline');
    const image = field('image');
    const removeImage = field('remove-image');
    const cover = part('cover');
    const coverImg = part('img');
    const coverEmoji = part('emoji');
    const originalImage = coverImg.getAttribute('src');
    let uploadedImage = null;

    const showImage = (src) => {
        if (src) {
            coverImg.src = src;
            coverImg.hidden = false;
            coverEmoji.hidden = true;
        } else {
            coverImg.hidden = true;
            coverEmoji.hidden = false;
        }
    };

    const updateText = () => {
        part('title').textContent = title.value.trim() || 'Your project title';
        const text = description.value.trim();
        part('description').textContent = text
            ? (text.length > 140 ? text.slice(0, 140) + '…' : text)
            : 'Your description appears here.';
    };

    const updateCategory = () => {
        const option = category.selectedOptions[0];
        if (!option) {
            return;
        }
        cover.className = cover.className.replace(/sp-cat-\S+/g, '').trim() + ' ' + option.dataset.css;
        coverEmoji.textContent = option.dataset.emoji;
        part('category').textContent = option.textContent.replace(option.dataset.emoji, '').trim();
    };

    const updateDeadline = () => {
        const target = part('deadline');
        if (!deadline.value) {
            target.textContent = 'Choose a deadline';
            return;
        }
        const today = new Date();
        today.setHours(0, 0, 0, 0);
        const days = Math.round((new Date(deadline.value + 'T00:00:00') - today) / 86400000);
        target.textContent = days < 0 ? 'Deadline passed' : days === 0 ? 'Last day' : days === 1 ? '1 day left' : `${days} days left`;
        target.classList.toggle('text-deadline-soon', days >= 0 && days <= 7);
        target.classList.toggle('fw-semibold', days >= 0 && days <= 7);
    };

    const updateSkills = () => {
        const checked = [...form.querySelectorAll('input[name="SelectedSkillIds"]:checked')];
        const box = part('skills');
        box.replaceChildren(...checked.map((input) => {
            const chip = document.createElement('span');
            chip.className = 'badge rounded-pill border me-1 mb-1 text-bg-light';
            chip.textContent = input.dataset.skillName;
            return chip;
        }));
        part('skill-count').textContent = checked.length;
    };

    const updateImage = () => {
        const file = image.files && image.files[0];
        if (file && file.type.startsWith('image/')) {
            const reader = new FileReader();
            reader.onload = () => {
                uploadedImage = reader.result;
                showImage(uploadedImage);
            };
            reader.readAsDataURL(file);
            return;
        }
        uploadedImage = null;
        showImage(removeImage && removeImage.checked ? null : originalImage);
    };

    // Hours per skill: only rows of selected skills are shown and sent; the preview shows the total
    const hoursRows = [...form.querySelectorAll('[data-skill-hours-row]')];
    const hoursEmpty = form.querySelector('[data-skill-hours-empty]');
    const updateGoal = () => {
        const total = hoursRows
            .filter((row) => !row.hidden)
            .reduce((sum, row) => sum + Math.max(0, Number(row.querySelector('input').value) || 0), 0);
        part('goal').textContent = total > 0 ? total : '–';
    };
    const updateHoursRows = () => {
        let any = false;
        hoursRows.forEach((row) => {
            const checkbox = form.querySelector(`#skill-${row.dataset.skillHoursRow}`);
            const show = Boolean(checkbox && checkbox.checked);
            const wasHidden = row.hidden;
            row.hidden = !show;
            row.querySelector('input').disabled = !show;
            if (show && wasHidden) {
                row.classList.remove('is-new');
                void row.offsetWidth;
                row.classList.add('is-new');
            }
            any = any || show;
        });
        if (hoursEmpty) {
            hoursEmpty.hidden = any;
        }
        updateGoal();
    };
    hoursRows.forEach((row) => row.querySelector('input').addEventListener('input', updateGoal));

    title.addEventListener('input', updateText);
    description.addEventListener('input', updateText);
    category.addEventListener('change', updateCategory);
    deadline.addEventListener('input', updateDeadline);
    deadline.addEventListener('change', updateDeadline);
    image.addEventListener('change', updateImage);
    if (removeImage) {
        removeImage.addEventListener('change', () => showImage(uploadedImage || (removeImage.checked ? null : originalImage)));
    }
    form.querySelectorAll('input[name="SelectedSkillIds"]').forEach((input) => {
        input.addEventListener('change', updateSkills);
        input.addEventListener('change', updateHoursRows);
    });

    updateText();
    updateCategory();
    updateDeadline();
    updateHoursRows();
})();

// Pledge form: hours slider, big number, quick buttons and number field stay in sync;
// the ticket on the right shows the chosen skill and hours; a hint compares with what the skill still needs
(() => {
    const range = document.querySelector('[data-hours-range]');
    const input = document.querySelector('[data-hours-input]');
    if (!range || !input) {
        return;
    }
    const form = range.closest('form');
    const display = document.querySelector('[data-hours-display]');
    const ticketHours = document.querySelector('[data-ticket-hours]');
    const ticketSkill = document.querySelector('[data-ticket-skill]');
    const hint = document.querySelector('[data-hours-hint]');
    const presets = [...document.querySelectorAll('[data-hours-preset]')];
    const skills = [...form.querySelectorAll('input[name="SkillId"]')];

    const bump = (element) => {
        if (!element) {
            return;
        }
        element.classList.remove('is-bump');
        void element.offsetWidth;
        element.classList.add('is-bump');
    };

    const updateHint = () => {
        if (!hint) {
            return;
        }
        const hours = Number(input.value) || 0;
        const skill = skills.find((s) => s.checked);
        const still = skill && skill.dataset.still !== '' ? Number(skill.dataset.still) : null;
        if (!skill) {
            hint.textContent = '';
        } else if (still === null) {
            hint.textContent = `${hours} h of ${skill.dataset.skillName} – about ${Math.max(1, Math.round(hours / 2))} evening${hours > 3 ? 's' : ''} of 2 hours.`;
        } else if (still === 0) {
            hint.textContent = `${skill.dataset.skillName} reached its goal – your extra hours are a bonus.`;
        } else if (hours >= still) {
            hint.textContent = `🎉 This covers everything ${skill.dataset.skillName} still needs (${still} h).`;
        } else {
            hint.textContent = `This covers ${Math.round(hours * 100 / still)}% of the ${still} h ${skill.dataset.skillName} still needs.`;
        }
    };

    const show = (hours, animate) => {
        range.style.setProperty('--fill', `${((hours - 1) / 199) * 100}%`);
        if (display && display.textContent !== String(hours)) {
            display.textContent = hours;
            if (animate) {
                bump(display);
            }
        }
        if (ticketHours) {
            ticketHours.textContent = hours;
        }
        presets.forEach((button) => button.classList.toggle('is-active', Number(button.dataset.hoursPreset) === hours));
        updateHint();
    };

    const set = (value, animate) => {
        const hours = Math.min(200, Math.max(1, Number(value) || 1));
        range.value = hours;
        input.value = hours;
        show(hours, animate);
    };

    range.addEventListener('input', () => { input.value = range.value; show(Number(range.value), false); });
    input.addEventListener('input', () => {
        if (input.value !== '') {
            const hours = Math.min(200, Math.max(1, Number(input.value)));
            range.value = hours;
            show(hours, true);
        }
    });
    input.addEventListener('change', () => set(input.value, true));
    presets.forEach((button) => button.addEventListener('click', () => set(button.dataset.hoursPreset, true)));

    skills.forEach((skill) => skill.addEventListener('change', () => {
        if (ticketSkill) {
            ticketSkill.textContent = skill.dataset.skillName;
            bump(ticketSkill);
        }
        updateHint();
    }));

    // Sending: the button fills up while the page posts
    form.addEventListener('submit', () => {
        const button = form.querySelector('.sp-send-btn');
        if (button && (!window.jQuery || !window.jQuery(form).valid || window.jQuery(form).valid())) {
            button.classList.add('is-sending');
        }
    });

    set(input.value, false);
})();

// "Ask for help" form: show the skills of the chosen project, preselect the first free one
(() => {
    const form = document.querySelector('[data-request-form]');
    if (!form) {
        return;
    }
    const hint = form.querySelector('[data-request-hint]');
    const groups = [...form.querySelectorAll('[data-request-skills]')];

    const show = (projectId) => {
        groups.forEach((group) => {
            const active = group.dataset.requestSkills === projectId;
            group.hidden = !active;
            group.querySelectorAll('input[name="SkillId"]').forEach((input) => {
                input.disabled = !active || input.dataset.blocked === 'true';
                if (!active) {
                    input.checked = false;
                }
            });
            if (active && !group.querySelector('input:checked')) {
                const first = group.querySelector('input[name="SkillId"][data-blocked="false"]');
                if (first) {
                    first.checked = true;
                }
            }
        });
        if (hint) {
            hint.hidden = Boolean(projectId);
        }
    };

    form.querySelectorAll('[data-request-project]').forEach((radio) => {
        radio.addEventListener('change', () => show(radio.value));
    });
})();

// Demo video pop-up: plays when opened, pauses when closed; chapters jump and follow the video
(() => {
    const modal = document.getElementById('sp-demo-modal');
    const video = modal && modal.querySelector('[data-demo-video]');
    if (!video) {
        return;
    }
    const buttons = [...modal.querySelectorAll('[data-demo-seek]')];

    const play = () => {
        const attempt = video.play();
        if (attempt && attempt.catch) {
            attempt.catch(() => { /* the user can press play */ });
        }
    };

    modal.addEventListener('shown.bs.modal', play);
    modal.addEventListener('hidden.bs.modal', () => video.pause());

    buttons.forEach((button) => button.addEventListener('click', () => {
        video.currentTime = Number(button.dataset.demoSeek);
        play();
    }));

    video.addEventListener('timeupdate', () => {
        let active = 0;
        buttons.forEach((button, i) => {
            if (video.currentTime + 0.3 >= Number(button.dataset.demoSeek)) {
                active = i;
            }
        });
        buttons.forEach((button, i) => {
            button.classList.toggle('is-active', i === active);
            button.setAttribute('aria-current', i === active ? 'true' : 'false');
        });
    });
})();

// Pop-up messages ("toasts") after an action: show, then hide on their own
document.querySelectorAll('.toast[data-sp-toast]').forEach((element) => {
    if (window.bootstrap) {
        window.bootstrap.Toast.getOrCreateInstance(element, { delay: 4500 }).show();
    }
});

// Home hero reveal effect: soft blobs follow the mouse and uncover a hidden picture
// (lime-tinted). On touch screens or when the mouse rests, a small blob drifts by itself.
// Fast: the blobs are drawn on a small mask (1/4 size) with soft gradients and scaled up once.
(() => {
    const hero = document.querySelector('[data-hero-reveal]');
    const canvas = hero && hero.querySelector('.sp-hero-reveal');
    if (!canvas || !canvas.getContext) {
        return;
    }

    const ctx = canvas.getContext('2d');
    const mask = document.createElement('canvas');
    const maskCtx = mask.getContext('2d');
    const maskScale = 0.25;
    const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const image = new Image();
    const blobs = [];
    const maxBlobs = 160;
    let tinted = null;
    let width = 0;
    let height = 0;
    let ratio = 1;
    let last = null;
    let lastMove = 0;
    let lastIdleBlob = 0;
    let lastFrame = 0;
    let visible = true;

    // The picture scaled to cover the hero and tinted lime once (not every frame)
    const buildTinted = () => {
        if (!image.naturalWidth || !width) {
            return;
        }
        tinted = document.createElement('canvas');
        tinted.width = canvas.width;
        tinted.height = canvas.height;
        const t = tinted.getContext('2d');
        const scale = Math.max(tinted.width / image.naturalWidth, tinted.height / image.naturalHeight);
        const w = image.naturalWidth * scale;
        const h = image.naturalHeight * scale;
        t.drawImage(image, (tinted.width - w) / 2, (tinted.height - h) / 2, w, h);
        t.globalCompositeOperation = 'multiply';
        t.fillStyle = '#cbf902';
        t.fillRect(0, 0, tinted.width, tinted.height);
    };

    const resize = () => {
        const rect = hero.getBoundingClientRect();
        ratio = Math.min(window.devicePixelRatio || 1, 2);
        width = rect.width;
        height = rect.height;
        canvas.width = Math.round(width * ratio);
        canvas.height = Math.round(height * ratio);
        mask.width = Math.max(1, Math.round(width * maskScale));
        mask.height = Math.max(1, Math.round(height * maskScale));
        buildTinted();
    };

    // life goes from 1 to 0; decay = how much life is lost per second
    const addBlob = (x, y, size, decay = 0.75) => {
        blobs.push({ x, y, r: size * (0.8 + Math.random() * 0.4), life: 1, decay });
        if (blobs.length > maxBlobs) {
            blobs.shift();
        }
    };

    // Fill the gap between two mouse positions so the trail has no holes
    const addTrail = (x, y) => {
        if (last) {
            const dx = x - last.x;
            const dy = y - last.y;
            const steps = Math.min(8, Math.floor(Math.hypot(dx, dy) / 22));
            for (let i = 1; i <= steps; i++) {
                addBlob(last.x + (dx * i) / (steps + 1), last.y + (dy * i) / (steps + 1), 90);
            }
        }
        addBlob(x, y, 100);
        last = { x, y };
    };

    hero.addEventListener('pointermove', (event) => {
        if (event.pointerType === 'touch') {
            return;
        }
        const rect = hero.getBoundingClientRect();
        addTrail(event.clientX - rect.left, event.clientY - rect.top);
        lastMove = performance.now();
    });

    hero.addEventListener('pointerleave', () => { last = null; });

    const draw = (now) => {
        requestAnimationFrame(draw);
        const seconds = Math.min(0.05, (now - (lastFrame || now)) / 1000);
        lastFrame = now;
        if (!visible || !tinted) {
            return;
        }

        // Nobody is moving the mouse: a small blob drifts slowly on the right side
        if (now - lastMove > 2500 && now - lastIdleBlob > 70) {
            lastIdleBlob = now;
            const t = now / 1000;
            const x = width * (0.76 + 0.14 * Math.sin(t * 0.35));
            const y = height * (0.5 + 0.25 * Math.sin(t * 0.7));
            addBlob(x, y, Math.min(75, width * 0.09), 1.2);
        }

        ctx.setTransform(1, 0, 0, 1, 0, 0);
        ctx.globalCompositeOperation = 'source-over';
        ctx.clearRect(0, 0, canvas.width, canvas.height);
        if (!blobs.length) {
            return;
        }

        // 1. Soft blobs on the small mask (radial gradients = soft edges, no blur filter)
        maskCtx.clearRect(0, 0, mask.width, mask.height);
        for (const blob of blobs) {
            const x = blob.x * maskScale;
            const y = blob.y * maskScale;
            const r = blob.r * maskScale * (1.25 - 0.3 * blob.life);
            const a = Math.min(1, blob.life * 1.5);
            const gradient = maskCtx.createRadialGradient(x, y, 0, x, y, r);
            gradient.addColorStop(0, `rgba(255,255,255,${a})`);
            gradient.addColorStop(0.5, `rgba(255,255,255,${a * 0.8})`);
            gradient.addColorStop(1, 'rgba(255,255,255,0)');
            maskCtx.fillStyle = gradient;
            maskCtx.beginPath();
            maskCtx.arc(x, y, r, 0, Math.PI * 2);
            maskCtx.fill();
            blob.life -= blob.decay * seconds;
        }

        // 2. Scale the mask up (smooth), then keep the tinted picture only where the mask is
        ctx.imageSmoothingEnabled = true;
        ctx.drawImage(mask, 0, 0, canvas.width, canvas.height);
        ctx.globalCompositeOperation = 'source-in';
        ctx.drawImage(tinted, 0, 0);
        ctx.globalCompositeOperation = 'source-over';

        while (blobs.length && blobs[0].life <= 0) {
            blobs.shift();
        }
    };

    if (reducedMotion) {
        return;
    }

    if ('IntersectionObserver' in window) {
        new IntersectionObserver((entries) => { visible = entries[0].isIntersecting; }).observe(hero);
    }

    window.addEventListener('resize', resize);
    image.onload = () => {
        resize();
        requestAnimationFrame(draw);
    };
    image.src = canvas.dataset.revealSrc;
})();
