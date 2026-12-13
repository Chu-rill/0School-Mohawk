var pane;
var mag;
var spread;

var substitutions

const sleep = ms => new Promise(r => setTimeout(r, ms));

// A few growth examples
// F
// F[-F][+F]
// FF[-F[-F][+F]][+F[+F][-F]]
// F[+F][-F]F[+F][-F][-F[+F][-F][-F[+F][-F]][+F[+F][-F]]][+F[+F][-F][+F[+F][-F]][-F[+F][-F]]]

function clear() {
    console.log("DELETE!");
    pane.innerHTML = "";
}

window.addEventListener("load", function () {
    pane = document.querySelector("#image");
    mag = 20;
    spread = 20;
    nodeSize = 2;
    document.querySelector("#dist").value = mag;
    document.querySelector("#nodeSize").value = nodeSize;
    console.log(pane);

    this.document.querySelector("#clearBTN").addEventListener("click", clear);
    this.document.querySelector("#redraw").addEventListener("click", redraw);
    
    loadMe();
    getPlant();
});


function getPlant() {
    fetch("getPlant.php")
      .then(resp => resp.json())
      .then( data => callback(data) );
}


function drawDot (pos) {
    const circle = document.createElementNS("http://www.w3.org/2000/svg", "circle");
    circle.setAttribute("cx", pos.x);
    circle.setAttribute("cy", pos.y);
    circle.setAttribute("r", nodeSize);
    circle.setAttribute("fill", "black");

    // Append the circle to the SVG
    pane.appendChild(circle);
}

function drawSegment(pos, magnitude) {
    let rads = pos.theta * (Math.PI / 180);
    let endX = pos.x + magnitude * Math.cos(rads);
    let endY = pos.y + magnitude * Math.sin(rads);

    const line = document.createElementNS("http://www.w3.org/2000/svg", "line");

    // Set attributes for the line
    line.setAttribute("x1", pos.x);
    line.setAttribute("y1", pos.y);
    line.setAttribute("x2", endX);
    line.setAttribute("y2", endY);
    line.setAttribute("stroke", "black");
    line.setAttribute("stroke-width", 2);

    // Append the line to the SVG
    pane.appendChild(line);

    pos.x = endX;
    pos.y = endY;

    return pos;
}

async function go(plant) {
    clear();
    mag = document.querySelector("#dist").value;
    nodeSize = document.querySelector("#nodeSize").value;
    if (plant === undefined) {
        plant = document.querySelector("#sandboxInput").value;
    } 
    let position = {"x" : 250, "y" : 590, "theta" : -90}
    let stack = [];

    let sleeptime = 200 / plant.length;

    drawDot(position);

    for (let i = 0; i < plant.length; i++) {
        console.log(plant[i] + " - " + JSON.stringify(position) );
        console.log("stack = " + JSON.stringify(stack));

        switch (plant[i]) {
            case '-' :
                position.theta -= spread;
                break;
            case '+' :
                position.theta += spread;
                break;
            case '[': // push current position on to the stack
                stack.push(JSON.stringify(position));
                break;
            case ']':
                position = JSON.parse(stack.pop());
                break;
            default :
                drawSegment(position, mag);
                drawDot(position);
                break;
        }
        if (sleeptime > 1) {
            await sleep(sleeptime);
        }
    }
}

// Load me.php
function loadMe () {
    var out = document.querySelector("#me");
    fetch("me.php")
      .then(resp => resp.text())
      .then( txt => out.innerHTML = txt );
}

function plantSeed() {
    let seed = document.querySelector("#seedInput").value;
    let steps = document.querySelector("#steps").value;
    let params = "seed=" + seed + "&steps=" + steps;
    fetch("plantSeed.php", {
        method: "POST",
        headers: {
            'Content-Type': 'application/x-www-form-urlencoded'
        },
        body : params
    })
      .then(resp => resp.json())
      .then( data => callback(data) );
}

function growOnce() {
    let pattern = document.querySelector("#pattern").value;
    let params = "pattern=" + pattern;
    fetch("grow.php", {
        method: "POST",
        headers: {
            'Content-Type': 'application/x-www-form-urlencoded'
        },
        body : params
    })
      .then(resp => resp.json())
      .then( data => callback(data) );
}

function redraw() {
    console.log("redrawing...");
    clear();
    getPlant();
}

function callback(resp) {
    if ("debug" in resp) console.log(resp.debug);
    if ("msg" in resp) document.querySelector("#outputMessage").innerHTML = resp.msg;
    if ("plant" in resp) go(resp.plant); 
}

function updateSpan(which,me) {
    document.querySelector(which).innerHTML = document.querySelector(me).value;
}
