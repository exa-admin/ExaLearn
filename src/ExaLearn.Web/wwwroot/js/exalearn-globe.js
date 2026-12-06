// ExaLearn Interactive 3D Orthographic Vector Globe & Natural Earth Atlas (powered by local Natural Earth 110m TopoJSON + D3-Geo)
window.ExaLearnGlobe = (() => {
    let worldTopo = null;
    let countriesGeo = null;
    let state = {
        containerId: null,
        dotNetRef: null,
        mode: "globe", // "globe" | "flat" | "europe"
        rotation: [-10, -42, 0], // Start centred on UK / Europe / Africa
        scaleFactor: 1.0,
        features: [],
        selectedId: null,
        quizActive: false,
        awaitingNext: false,
        targetId: null,
        lastClickedId: null,
        svg: null,
        projection: null,
        pathGen: null,
        width: 820,
        height: 500
    };

    async function ensureData() {
        if (countriesGeo) return;
        const resp = await fetch("/lib/countries-110m.json");
        worldTopo = await resp.json();
        countriesGeo = topojson.feature(worldTopo, worldTopo.objects.countries);
    }

    function createProjection() {
        const w = state.width;
        const h = state.height;
        if (state.mode === "globe") {
            const r = Math.min(w, h) * 0.45 * state.scaleFactor;
            return d3.geoOrthographic()
                .scale(r)
                .translate([w / 2, h / 2])
                .clipAngle(90)
                .rotate(state.rotation);
        }
        if (state.mode === "europe") {
            return d3.geoMercator()
                .center([8, 49.5])
                .scale(510 * state.scaleFactor)
                .translate([w / 2, h / 2]);
        }
        // Flat Natural Earth cartographic projection
        return d3.geoNaturalEarth1()
            .scale(152 * state.scaleFactor)
            .translate([w / 2, h / 2 + 12]);
    }

    function isPointVisible(lon, lat) {
        if (state.mode !== "globe") return true;
        const centerLon = -state.rotation[0];
        const centerLat = -state.rotation[1];
        const dist = d3.geoDistance([lon, lat], [centerLon, centerLat]);
        return dist < Math.PI / 2 - 0.04;
    }

    function getPinColor(f) {
        if (state.quizActive && state.awaitingNext) {
            if (state.targetId === f.id) return "#10B981";
            if (state.lastClickedId === f.id) return "#EF4444";
        }
        if (state.selectedId === f.id && !state.quizActive) return "#2563EB";
        if (f.category === "Mountain") return "#F59E0B";
        if (f.category === "Sea") return "#06B6D4";
        if (f.category === "Continent") return "#8B5CF6";
        return "#3B82F6";
    }

    function getCountryFill(countryIso) {
        const match = state.features.find(f => f.isoNumeric && String(f.isoNumeric) === String(countryIso));
        if (match) {
            if (state.quizActive && state.awaitingNext) {
                if (state.targetId === match.id) return "#10B981";
                if (state.lastClickedId === match.id) return "#EF4444";
            }
            if (state.selectedId === match.id && !state.quizActive) return "#3B82F6";
            return "#3B8A68"; // Interactive highlightable country
        }
        return "#2D6A52";
    }

    function render() {
        const container = document.getElementById(state.containerId);
        if (!container || !countriesGeo) return;

        state.projection = createProjection();
        state.pathGen = d3.geoPath().projection(state.projection);

        container.innerHTML = "";
        const svg = d3.select(container)
            .append("svg")
            .attr("viewBox", `0 0 ${state.width} ${state.height}`)
            .style("width", "100%")
            .style("height", "auto")
            .style("display", "block")
            .style("border-radius", "12px")
            .style("background", "#071830")
            .style("cursor", state.mode === "globe" ? "grab" : "default")
            .style("user-select", "none");

        state.svg = svg;

        // Defs: 3D Ocean Shading & Soft Rim Glow
        const defs = svg.append("defs");
        const oceanGrad = defs.append("radialGradient")
            .attr("id", "exaOcean3d")
            .attr("cx", "38%").attr("cy", "34%").attr("r", "68%");
        oceanGrad.append("stop").attr("offset", "0%").attr("stop-color", "#2563A6");
        oceanGrad.append("stop").attr("offset", "55%").attr("stop-color", "#143D73");
        oceanGrad.append("stop").attr("offset", "100%").attr("stop-color", "#0A2042");

        const rimGrad = defs.append("radialGradient")
            .attr("id", "exaRimGlow")
            .attr("cx", "50%").attr("cy", "50%").attr("r", "50%");
        rimGrad.append("stop").attr("offset", "84%").attr("stop-color", "#38BDF8").attr("stop-opacity", "0");
        rimGrad.append("stop").attr("offset", "100%").attr("stop-color", "#38BDF8").attr("stop-opacity", "0.28");

        // Ocean Sphere / Map Backdrop
        const sphere = { type: "Sphere" };
        if (state.mode === "globe") {
            svg.append("path")
                .datum(sphere)
                .attr("d", state.pathGen)
                .attr("fill", "url(#exaOcean3d)")
                .attr("stroke", "#38BDF8")
                .attr("stroke-opacity", 0.5)
                .attr("stroke-width", 1.5);
        } else {
            svg.append("rect")
                .attr("width", state.width)
                .attr("height", state.height)
                .attr("fill", "#10325E");
            svg.append("path")
                .datum(sphere)
                .attr("d", state.pathGen)
                .attr("fill", "url(#exaOcean3d)")
                .attr("stroke", "#38BDF8")
                .attr("stroke-opacity", 0.35);
        }

        // Graticule (15 deg lat/lon grid)
        const graticule = d3.geoGraticule().step([20, 20]);
        svg.append("path")
            .datum(graticule())
            .attr("d", state.pathGen)
            .attr("fill", "none")
            .attr("stroke", "#93C5FD")
            .attr("stroke-opacity", 0.16)
            .attr("stroke-width", 0.8);

        // Equator line highlight
        const equator = { type: "LineString", coordinates: d3.range(-180, 181, 5).map(lon => [lon, 0]) };
        svg.append("path")
            .datum(equator)
            .attr("d", state.pathGen)
            .attr("fill", "none")
            .attr("stroke", "#F59E0B")
            .attr("stroke-opacity", 0.42)
            .attr("stroke-width", 1.1)
            .attr("stroke-dasharray", "5 4");

        // Real Natural Earth 110m Country Vector Polygons
        const countriesGroup = svg.append("g");
        countriesGroup.selectAll("path")
            .data(countriesGeo.features)
            .enter()
            .append("path")
            .attr("d", state.pathGen)
            .attr("fill", d => getCountryFill(d.id))
            .attr("stroke", "#A7F3D0")
            .attr("stroke-opacity", 0.55)
            .attr("stroke-width", state.mode === "europe" ? 1.0 : 0.65)
            .style("cursor", d => state.features.some(f => f.isoNumeric && String(f.isoNumeric) === String(d.id)) ? "pointer" : "inherit")
            .on("mouseenter", function (event, d) {
                const match = state.features.find(f => f.isoNumeric && String(f.isoNumeric) === String(d.id));
                if (match && !(state.quizActive && state.awaitingNext)) {
                    d3.select(this).attr("fill", "#60A5FA");
                }
            })
            .on("mouseleave", function (event, d) {
                d3.select(this).attr("fill", getCountryFill(d.id));
            })
            .on("click", function (event, d) {
                const match = state.features.find(f => f.isoNumeric && String(f.isoNumeric) === String(d.id));
                if (match && state.dotNetRef) {
                    event.stopPropagation();
                    state.dotNetRef.invokeMethodAsync("OnFeatureSelectedFromJs", match.id);
                }
            });

        // Subtle 3D Spherical Atmosphere Highlight
        if (state.mode === "globe") {
            svg.append("path")
                .datum(sphere)
                .attr("d", state.pathGen)
                .attr("fill", "url(#exaRimGlow)")
                .style("pointer-events", "none");
        }

        // Interactive Feature Markers (Mountains, Seas, Continents, Countries)
        // Render highlighted features last (on top) and avoid overlapping labels.
        const markersGroup = svg.append("g");
        const isPriority = f =>
            state.selectedId === f.id
            || (state.quizActive && state.awaitingNext && (state.targetId === f.id || state.lastClickedId === f.id));

        const visibleMarkers = [];
        state.features.forEach(f => {
            if (!isPointVisible(f.lon, f.lat)) return;
            const projected = state.projection([f.lon, f.lat]);
            if (!projected || Number.isNaN(projected[0]) || Number.isNaN(projected[1])) return;
            const [x, y] = projected;
            if (x < 6 || x > state.width - 6 || y < 6 || y > state.height - 6) return;
            visibleMarkers.push({ f, x, y, priority: isPriority(f) });
        });

        // Claim label rectangles priority-first so selected/target labels always display clearly
        const placedBoxes = [];
        const labelVisible = new Set();
        const overlap = (a, b) => !(a.x2 < b.x1 || a.x1 > b.x2 || a.y2 < b.y1 || a.y1 > b.y2);
        const labelOrder = [...visibleMarkers].sort((a, b) => Number(b.priority) - Number(a.priority));
        labelOrder.forEach(({ f, x, y, priority }) => {
            const wantLabel = !state.quizActive || (state.awaitingNext && (state.targetId === f.id || state.lastClickedId === f.id));
            if (!wantLabel) return;
            const halfW = (f.name.length * 6.4 + 12) / 2;
            const box = { x1: x - halfW, y1: y - 26, x2: x + halfW, y2: y - 10 };
            if (priority || !placedBoxes.some(b => overlap(box, b))) {
                placedBoxes.push(box);
                labelVisible.add(f.id);
            }
        });

        // Draw non-priority markers first, priority markers on top
        const drawOrder = [...visibleMarkers].sort((a, b) => Number(a.priority) - Number(b.priority));
        drawOrder.forEach(({ f, x, y }) => {
            const fill = getPinColor(f);
            const showLabel = labelVisible.has(f.id);
            const isHighlighted = state.selectedId === f.id || (state.quizActive && state.awaitingNext && state.targetId === f.id);

            const g = markersGroup.append("g")
                .attr("transform", `translate(${x}, ${y})`)
                .style("cursor", "pointer")
                .on("click", (ev) => {
                    ev.stopPropagation();
                    if (state.dotNetRef) {
                        state.dotNetRef.invokeMethodAsync("OnFeatureSelectedFromJs", f.id);
                    }
                });

            g.append("title").text(`${f.name} (${f.category})`);

            if (isHighlighted) {
                g.append("circle").attr("r", 15).attr("fill", fill).attr("fill-opacity", 0.30);
            }

            if (f.category === "Mountain") {
                // Crisp double-peak mountain range glyph
                g.append("polygon")
                    .attr("points", "0,-10 -10,7 10,7")
                    .attr("fill", fill)
                    .attr("stroke", "#FFFFFF")
                    .attr("stroke-width", 1.6);
                g.append("polygon")
                    .attr("points", "0,-10 -3.5,-3 3.5,-3")
                    .attr("fill", "#FFFFFF")
                    .attr("fill-opacity", 0.85);
            } else if (f.category === "Sea") {
                g.append("rect")
                    .attr("x", -8).attr("y", -8).attr("width", 16).attr("height", 16).attr("rx", 4)
                    .attr("fill", fill)
                    .attr("stroke", "#FFFFFF")
                    .attr("stroke-width", 1.6);
                g.append("path")
                    .attr("d", "M -4,1 Q -2,-2 0,1 T 4,1")
                    .attr("fill", "none")
                    .attr("stroke", "#FFFFFF")
                    .attr("stroke-width", 1.5);
            } else {
                g.append("circle")
                    .attr("r", f.category === "Continent" ? 8.5 : 6.5)
                    .attr("fill", fill)
                    .attr("stroke", "#FFFFFF")
                    .attr("stroke-width", 1.6);
            }

            if (showLabel) {
                g.append("text")
                    .attr("y", -13)
                    .attr("text-anchor", "middle")
                    .attr("fill", "#FFFFFF")
                    .attr("font-size", state.mode === "europe" ? "11px" : "10.5px")
                    .attr("font-weight", "700")
                    .attr("stroke", "#071830")
                    .attr("stroke-width", "3.2")
                    .attr("paint-order", "stroke")
                    .text(f.name);
            }
        });

        // Smooth Drag-to-Spin for 3D Globe Mode
        if (state.mode === "globe") {
            const drag = d3.drag()
                .on("start", () => svg.style("cursor", "grabbing"))
                .on("drag", (event) => {
                    const sensitivity = 0.35 / state.scaleFactor;
                    state.rotation[0] += event.dx * sensitivity;
                    state.rotation[1] = Math.max(-75, Math.min(75, state.rotation[1] - event.dy * sensitivity));
                    render();
                })
                .on("end", () => svg.style("cursor", "grab"));
            svg.call(drag);
        }
    }

    return {
        async initOrUpdate(containerId, dotNetRef, options) {
            await ensureData();
            state.containerId = containerId;
            state.dotNetRef = dotNetRef;
            state.mode = options.mode || "globe";
            state.features = options.features || [];
            state.selectedId = options.selectedId || null;
            state.quizActive = !!options.quizActive;
            state.awaitingNext = !!options.awaitingNext;
            state.targetId = options.targetId || null;
            state.lastClickedId = options.lastClickedId || null;
            if (options.focusLon !== null && options.focusLon !== undefined && state.mode === "globe") {
                state.rotation = [-options.focusLon, -options.focusLat, 0];
            }
            render();
        },
        rotateTo(lon, lat) {
            if (state.mode !== "globe") return;
            const start = [...state.rotation];
            const end = [-lon, -lat, 0];
            const interp = d3.interpolate(start, end);
            d3.transition().duration(550).tween("rotate", () => t => {
                state.rotation = interp(t);
                render();
            });
        },
        zoom(delta) {
            state.scaleFactor = Math.max(0.75, Math.min(2.4, state.scaleFactor + delta));
            render();
        },
        resetZoom() {
            state.scaleFactor = 1.0;
            render();
        }
    };
})();
