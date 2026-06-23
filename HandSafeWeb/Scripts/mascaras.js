document.addEventListener("DOMContentLoaded", function () {
    const cnpj = document.getElementById("Cnpj");
    const telefone = document.getElementById("Telefone");
    const estado = document.getElementById("Estado");

    if (cnpj) {
        cnpj.addEventListener("input", function () {
            let valor = this.value.replace(/\D/g, "").slice(0, 14);

            valor = valor.replace(/^(\d{2})(\d)/, "$1.$2");
            valor = valor.replace(/^(\d{2})\.(\d{3})(\d)/, "$1.$2.$3");
            valor = valor.replace(/\.(\d{3})(\d)/, ".$1/$2");
            valor = valor.replace(/(\d{4})(\d)/, "$1-$2");

            this.value = valor;
        });
    }

    if (telefone) {
        telefone.addEventListener("input", function () {
            let valor = this.value.replace(/\D/g, "").slice(0, 11);

            valor = valor.replace(/^(\d{2})(\d)/, "($1) $2");

            if (valor.replace(/\D/g, "").length === 11) {
                valor = valor.replace(/(\d{5})(\d{4})$/, "$1-$2");
            } else {
                valor = valor.replace(/(\d{4})(\d{4})$/, "$1-$2");
            }

            this.value = valor;
        });
    }

    if (estado) {
        estado.addEventListener("input", function () {
            this.value = this.value
                .replace(/[^a-zA-Z]/g, "")
                .toUpperCase()
                .slice(0, 2);
        });
    }
});