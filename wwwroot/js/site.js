// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener('DOMContentLoaded', () => {
    const modal = document.getElementById('aiRecipeModal');
    const trigger = document.getElementById('aiRecipeTrigger');
    const form = document.getElementById('aiRecipeForm');
    const resultBox = document.getElementById('aiRecipeResult');

    const closeModal = () => {
        modal?.classList.remove('active');
    };

    trigger?.addEventListener('click', () => {
        modal?.classList.add('active');
        resultBox?.setAttribute('hidden', 'hidden');
    });

    modal?.addEventListener('click', (evt) => {
        if (evt.target instanceof HTMLElement && evt.target.dataset.close === 'true') {
            closeModal();
        }
    });

    form?.addEventListener('submit', (evt) => {
        evt.preventDefault();
        if (!resultBox) {
            return;
        }
        const ingredientsField = document.getElementById('aiIngredients');
        const text = ingredientsField instanceof HTMLTextAreaElement ? ingredientsField.value : '';
        const suggestion = text ? text.split(',')[0].trim() || 'sezon malzemeleri' : 'sezon malzemeleri';
        const titleEl = resultBox.querySelector('.result-title');
        const bodyEl = resultBox.querySelector('.result-body');
        if (titleEl) {
            titleEl.textContent = `${suggestion.toUpperCase()} ile AI Tarifi`;
        }
        if (bodyEl) {
            bodyEl.textContent = `${suggestion} kullanarak 25 dakikada hazırlayabileceğiniz sağlıklı bir tavada pişirme menüsü öneriyoruz.`;
        }
        resultBox.removeAttribute('hidden');
    });

    const chips = document.querySelectorAll('.diet-filter .filter-chip');
    const dietCards = document.querySelectorAll('.filter-area [data-tags], .filter-area [data-tag]');
    const dietSearchInput = document.getElementById('dietSearch');
    const recipesSearchInput = document.getElementById('recipesSearch');
    const recipeCards = document.querySelectorAll('.recipes-grid [data-title]');

    const normalize = (text) => (text || '')
        .toLocaleLowerCase('tr-TR')
        .normalize('NFD')
        .replace(/[\u0300-\u036f]/g, '')
        .replace(/[^a-z0-9]/g, '');

    let currentDietFilter = 'all';
    let currentDietSearch = '';

    const getDietTags = (card) => {
        const raw = card.dataset.tags ?? card.dataset.tag ?? '';
        return raw
            .split(',')
            .map(tag => normalize(tag))
            .filter(Boolean);
    };

    const applyDietVisibility = () => {
        dietCards.forEach(card => {
            if (!(card instanceof HTMLElement)) return;
            const tags = getDietTags(card);
            const title = normalize(card.dataset.title ?? card.querySelector('h3')?.textContent ?? '');
            const tagMatch = currentDietFilter === 'all' || tags.includes(currentDietFilter);
            const textMatch = !currentDietSearch || title.includes(currentDietSearch);
            card.hidden = !(tagMatch && textMatch);
        });
    };

    chips.forEach(chip => {
        chip.addEventListener('click', () => {
            chips.forEach(c => c.classList.remove('active'));
            chip.classList.add('active');
            currentDietFilter = normalize(chip.dataset.filter ?? 'all');
            applyDietVisibility();
        });
    });

    dietSearchInput?.addEventListener('input', () => {
        currentDietSearch = normalize(dietSearchInput.value);
        applyDietVisibility();
    });

    const applyRecipeSearch = () => {
        if (!recipesSearchInput) return;
        const term = normalize(recipesSearchInput.value);
        recipeCards.forEach(card => {
            if (!(card instanceof HTMLElement)) return;
            const title = normalize(card.dataset.title ?? card.querySelector('h3')?.textContent ?? '');
            card.hidden = term ? !title.includes(term) : false;
        });
    };

    recipesSearchInput?.addEventListener('input', applyRecipeSearch);

    const carouselButtons = document.querySelectorAll('.carousel-button');
    carouselButtons.forEach(button => {
        const targetId = button.getAttribute('data-target');
        const track = targetId ? document.getElementById(targetId) : null;
        if (!track) {
            return;
        }

        const direction = button.classList.contains('next') ? 1 : -1;
        button.addEventListener('click', () => {
            const amount = track.clientWidth * 0.9 * direction;
            track.scrollBy({ left: amount, behavior: 'smooth' });
        });
    });
});
