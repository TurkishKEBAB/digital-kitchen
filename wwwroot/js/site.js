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
    const dietCards = document.querySelectorAll('.filter-area [data-tag]');

    const normalize = (text) => (text || '').toLowerCase().replace(/[^a-z0-9]/g, '');

    const applyFilter = (filter) => {
        const normalizedFilter = normalize(filter);
        dietCards.forEach(card => {
            if (!(card instanceof HTMLElement)) return;
            const tag = normalize(card.dataset.tag ?? '');
            const matches = normalizedFilter === 'all' || tag === normalizedFilter;
            card.hidden = !matches;
        });
    };

    chips.forEach(chip => {
        chip.addEventListener('click', () => {
            chips.forEach(c => c.classList.remove('active'));
            chip.classList.add('active');
            applyFilter(chip.dataset.filter ?? 'all');
        });
    });
});
