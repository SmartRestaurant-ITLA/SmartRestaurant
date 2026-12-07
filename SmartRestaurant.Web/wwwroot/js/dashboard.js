
document.addEventListener("DOMContentLoaded", function () {

    // =====================================
    // ANIMACIONES PROGRESIVAS
    // =====================================

    document.querySelectorAll(".db-kpi, .db-card")
        .forEach((element, index) => {

            element.style.setProperty(
                "--delay",
                `${Math.min(index, 10) * 65}ms`
            );

        });

    document.querySelectorAll(".db-table-item")
        .forEach((element, index) => {

            element.style.setProperty(
                "--delay",
                `${index * 45}ms`
            );

        });

    // =====================================
    // MENÚ RESPONSIVE
    // =====================================

    const menuToggle = document.getElementById("dbMenuToggle");
    const overlay = document.getElementById("dbOverlay");

    function setMenu(open) {

        document.body.classList.toggle("db-menu-open", open);

        menuToggle?.setAttribute(
            "aria-expanded",
            String(open)
        );

    }

    menuToggle?.addEventListener("click", function () {

        setMenu(
            !document.body.classList.contains("db-menu-open")
        );

    });

    overlay?.addEventListener("click", () => setMenu(false));

    window.addEventListener("resize", function () {

        if (window.innerWidth > 950) {
            setMenu(false);
        }

    });

    // =====================================
    // BUSCADOR DE MÓDULOS
    // =====================================

    const search = document.getElementById("dbModuleSearch");

    const links = Array.from(
        document.querySelectorAll("[data-module]")
    );

    function normalize(value) {

        return value.normalize("NFD")
            .replace(/[\u0300-\u036f]/g, "")
            .toLowerCase()
            .trim();

    }

    search?.addEventListener("input", function () {

        const query = normalize(search.value);

        links.forEach(link => {

            link.hidden = !normalize(
                link.dataset.module || ""
            ).includes(query);

        });

    });

    document.addEventListener("keydown", function (event) {

        if ((event.ctrlKey || event.metaKey) &&
            event.key.toLowerCase() === "k" &&
            search?.offsetParent !== null) {

            event.preventDefault();
            search?.focus();

        }

        if (event.key === "Escape") {

            setMenu(false);

            if (search) {

                search.value = "";

                links.forEach(link => {
                    link.hidden = false;
                });

                search.blur();

            }

        }

    });

    // =====================================
    // GRÁFICO SVG DE VENTAS
    // =====================================

    const chart = document.getElementById("dbSalesChart");

    if (!chart) return;

    let data;

    try {

        data = JSON.parse(chart.dataset.points || "[]");

    } catch {

        return;

    }

    if (!Array.isArray(data) || !data.length) return;

    data = data.map(point => ({

        label: String(point.Label),

        amount: Number(point.Amount)

    })).filter(point => Number.isFinite(point.amount));

    if (!data.length) return;

    const ns = "http://www.w3.org/2000/svg";

    const width = 440;
    const height = 240;

    const left = 62;
    const right = 18;
    const top = 18;
    const bottom = 30;

    const plotWidth = width - left - right;
    const plotHeight = height - top - bottom;

    const maximum = Math.max(1, ...data.map(p => p.amount));
    const minimum = Math.min(0, ...data.map(p => p.amount));

    const range = maximum - minimum;

    const currency = new Intl.NumberFormat("es-DO", {

        style: "currency",

        currency: "DOP",

        maximumFractionDigits: 0

    });

    function createSvg(tag, attrs = {}, content = "") {

        const element = document.createElementNS(ns, tag);

        Object.entries(attrs).forEach(([key, value]) => {
            element.setAttribute(key, String(value));
        });

        if (content !== "") {
            element.textContent = content;
        }

        return element;

    }

    chart.replaceChildren();

    // Degradado del área del gráfico.

    const defs = createSvg("defs");

    const gradient = createSvg("linearGradient", {
        id: "dbSalesGradient",
        x1: "0",
        y1: "0",
        x2: "0",
        y2: "1"
    });

    gradient.append(

        createSvg("stop", {
            offset: "0%",
            "stop-color": "#62adff",
            "stop-opacity": ".55"
        }),

        createSvg("stop", {
            offset: "100%",
            "stop-color": "#62adff",
            "stop-opacity": ".05"
        })

    );

    defs.appendChild(gradient);
    chart.appendChild(defs);

    // Líneas horizontales y valores.

    for (let i = 0; i <= 4; i++) {

        const value = maximum - range * i / 4;

        const y = top + plotHeight * i / 4;

        chart.appendChild(createSvg("line", {

            x1: left,
            y1: y,
            x2: width - right,
            y2: y,

            class: "db-chart-grid"

        }));

        chart.appendChild(createSvg("text", {

            x: left - 8,
            y: y + 4,

            "text-anchor": "end"

        }, currency.format(value)));

    }

    // Posiciones de cada dato.

    const points = data.map((point, index) => ({

        x: left + plotWidth *
            (data.length === 1
                ? .5
                : index / (data.length - 1)),

        y: top + plotHeight *
            (maximum - point.amount) / range,

        ...point

    }));

    const linePath = points.map((point, index) =>

        `${index === 0 ? "M" : "L"} ${point.x} ${point.y}`

    ).join(" ");

    const zeroY = top + plotHeight * maximum / range;

    const areaPath =

        `${linePath} L ${points.at(-1).x} ${zeroY}` +
        ` L ${points[0].x} ${zeroY} Z`;

    chart.appendChild(createSvg("path", {

        d: areaPath,

        fill: "url(#dbSalesGradient)",

        class: "db-chart-area"

    }));

    chart.appendChild(createSvg("path", {

        d: linePath,

        pathLength: 1,

        class: "db-chart-line"

    }));

    // Puntos, etiquetas y valores al pasar el cursor.

    points.forEach(point => {

        const circle = createSvg("circle", {

            cx: point.x,
            cy: point.y,
            r: 4,

            class: "db-chart-point"

        });

        circle.appendChild(createSvg(

            "title",

            {},

            `${point.label}: ${currency.format(point.amount)}`

        ));

        chart.appendChild(circle);

        chart.appendChild(createSvg("text", {

            x: point.x,
            y: height - 8,

            "text-anchor": "middle"

        }, point.label));

    });

});
