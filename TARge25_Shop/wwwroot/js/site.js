function setupAutocomplete(inputId, resultId, hiddenInputId, endpointUrl) {
    const input = document.getElementById(inputId);
    const result = document.getElementById(resultId);
    const hiddenInput = document.getElementById(hiddenInputId);

    input.addEventListener('input', async function () {
        const query = this.value.trim();
        hiddenInput.value = '';

        if (query.length < 2) {
            result.innerHTML = '';
            return;
        }

        const response = await fetch(`${endpointUrl}?query=${encodeURIComponent(query)}`);
        const items = await response.json();

        result.innerHTML = '';
        items.forEach(item => {
            const li = document.createElement('li');
            li.className = 'list-group-item list-group-item-action';
            li.style.cursor = 'pointer';
            const list = [item.label, item.label2, item.label3];
            const resultString = list
                .filter(element => element != null)
                .join(" - ");
            li.textContent = resultString

            // Kui klikida tulemusele
            li.addEventListener('click', () => {
                input.value = resultString;
                hiddenInput.value = item.id;
                result.innerHTML = '';
            });

            result.appendChild(li);
        });
    });
}