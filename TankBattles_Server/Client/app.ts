const serverUrl = "";

let playerId: number | null = null;

const canvas =
    document.getElementById(
        "gameCanvas"
    ) as HTMLCanvasElement;

const context =
    canvas.getContext("2d")!;

const tileSize = 20;

let maze: any = null;


const wallTextures = new Map<string, HTMLImageElement>();

function getWallTexture(url: string): HTMLImageElement {
    let texture = wallTextures.get(url);

    if (!texture) {
        texture = new Image();
        texture.src = url;

        wallTextures.set(url, texture);
    }

    return texture;
}



let gameActive = false;
let playerReady = false;
let lobbyInterval: number | null = null;
let lastServerMode = ""; 
let gameMode = "";

interface LobbyPlayer {
    id: number;
    name: string;
    isReady: boolean;
    teamId: number;
}

interface LobbyResponse {
    name: string;
    hostId: number | null;
    gameMode: string;
    isStarted: boolean;
    requiredPlayers: number;
    canStart: boolean;
    players: LobbyPlayer[];
}


document
    .getElementById("joinButton")!
    .addEventListener("click", joinGame);

document
    .getElementById("readyButton")!
    .addEventListener("click", toggleReady);

document
    .getElementById("startGameButton")!
    .addEventListener("click", startLobbyGame);

document
    .getElementById("changeGameModeButton")!
    .addEventListener("click", changeGameMode);

document
    .getElementById("changeTeamButton")!
    .addEventListener("click", changeTeam);

async function initLogin(): Promise<void> {
    try {
        const response = await fetch(`${serverUrl}/lobby`);
        if (!response.ok) return;
        const lobby: LobbyResponse = await response.json();
        document.getElementById("teamSelect")!
            .classList.toggle("hidden", lobby.gameMode !== "Team");
    } catch { /* server not reachable yet, leave hidden */ }
}
initLogin();



async function joinGame(): Promise<void> {
    const input =
        document.getElementById(
            "nameInput"
        ) as HTMLInputElement;

    const tankSelect =
        document.getElementById(
            "tankType"
        ) as HTMLSelectElement;

    const name = input.value.trim();
    const tankType = tankSelect.value.trim();

    const teamSelect = document.getElementById("teamSelect") as HTMLSelectElement;
    const teamQuery = teamSelect.classList.contains("hidden") ? "" : `?team=${teamSelect.value}`;


    if (!name || !tankType)
        return;
    const team = (document.getElementById("teamSelect") as HTMLSelectElement).value;
    const response =
        await fetch(
            `${serverUrl}/join/${encodeURIComponent(name)}/${encodeURIComponent(tankType)}?${teamQuery}`,
            {
                method: "POST"
            }
        );

    if (!response.ok)
        return;

    const player =
        await response.json();

    playerId = player.id;

    document
        .getElementById("playerName")!
        .textContent = name;

    document
        .getElementById("lobbyPlayerName")!
        .textContent = name;

    document
        .getElementById("login")!
        .classList.add("hidden");

    document
        .getElementById("lobby")!
        .classList.remove("hidden");

    await updateLobby();
    
    const preview = await fetch(`${serverUrl}/maze/preview`);
    const previewEl = document.getElementById("mapPreview");
    if (previewEl) previewEl.textContent = await preview.text();

    lobbyInterval =
        window.setInterval(
            updateLobby,
            500
        );
}


async function toggleReady(): Promise<void> {
    if (playerId === null)
        return;

    playerReady = !playerReady;

    const response =
        await fetch(
            `${serverUrl}/ready/${playerId}/${playerReady}`,
            {
                method: "POST"
            }
        );

    if (!response.ok) {
        playerReady = !playerReady;
        return;
    }

    updateReadyButton();

    await updateLobby();
}


function updateReadyButton(): void {
    const readyButton =
        document.getElementById(
            "readyButton"
        ) as HTMLButtonElement;

    readyButton.textContent =
        playerReady
            ? "Not ready"
            : "Ready";
}


async function changeGameMode(): Promise<void> {
    if (playerId === null)
        return;

    const select =
        document.getElementById(
            "gameModeSelect"
        ) as HTMLSelectElement;

    const gameMode = select.value;

    const response =
        await fetch(
            `${serverUrl}/lobby/mode/${playerId}/${encodeURIComponent(gameMode)}`,
            {
                method: "POST"
            }
        );

    if (!response.ok) {
        console.log("Could not change game mode");
        select.value = lastServerMode;
        return;
    }

    await updateLobby();
}


async function startLobbyGame(): Promise<void> {
    if (playerId === null)
        return;

    const response =
        await fetch(
            `${serverUrl}/lobby/start/${playerId}`,
            {
                method: "POST"
            }
        );

    if (!response.ok)
        return;

    await updateLobby();
}


async function updateLobby(): Promise<void> {
    if (playerId === null)
        return;

    const response =
        await fetch(
            `${serverUrl}/lobby`
        );

    if (!response.ok)
        return;

    const lobby: LobbyResponse =
        await response.json();

    document
        .getElementById("gameModeValue")!
        .textContent = lobby.gameMode;
    
    document.getElementById("teamPicker")!
        .classList.toggle("hidden", lobby.gameMode !== "Team");
    const gameModeSelect =
        document.getElementById(
            "gameModeSelect"
        ) as HTMLSelectElement;

    if (lobby.gameMode !== lastServerMode) {
        gameModeSelect.value = lobby.gameMode;
        lastServerMode = lobby.gameMode;
    }
    const playerList =
        document.getElementById(
            "lobbyPlayers"
        ) as HTMLUListElement;

    playerList.innerHTML = "";

    for (const player of lobby.players) {
        const item =
            document.createElement("li");

        const name =
            document.createElement("span");

        const status =
            document.createElement("span");

        gameMode = lobby.gameMode;

        const teamSuffix =
            lobby.gameMode === "Team"
                ? ` (Team ${player.teamId})`
                : "";

        name.textContent =
            (player.id === lobby.hostId
                ? `${player.name} (Host)`
                : player.name)
            + teamSuffix;

        status.textContent =
            player.isReady
                ? "Ready"
                : "Not ready";

        item.appendChild(name);
        item.appendChild(status);

        playerList.appendChild(item);

        if (player.id === playerId) {
            playerReady = player.isReady;
            updateReadyButton();
            (document.getElementById("lobbyTeamSelect") as HTMLSelectElement).value = String(player.teamId);
            document.getElementById("playerName")!.textContent =
            lobby.gameMode === "Team"
                ? `${player.name} (Team ${player.teamId})`
                : player.name;

        }
    }

    const isHost =
        lobby.hostId === playerId;

    document
        .getElementById("teamPicker")!
        .classList.toggle("hidden", lobby.gameMode !== "Team");

    document
            .getElementById("hostControls")!
            .classList.toggle(
            "hidden",
            !isHost
        );

    const startButton =
        document.getElementById(
            "startGameButton"
        ) as HTMLButtonElement;

    startButton.disabled =
        !lobby.canStart;

    document
        .getElementById("lobbyStatus")!
        .textContent =
        lobby.canStart
            ? "Ready to start"
            : `Waiting for ${lobby.requiredPlayers} player(s) and ready status`;

    if (lobby.isStarted)
        startGame();
}


function startGame(): void {
    if (gameActive)
        return;

    gameActive = true;

    if (lobbyInterval !== null) {
        window.clearInterval(
            lobbyInterval
        );

        lobbyInterval = null;
    }

    document
        .getElementById("lobby")!
        .classList.add("hidden");

    document
        .getElementById("game")!
        .classList.remove("hidden");

    loadMaze();
}


async function loadMaze(): Promise<void> {
    const response =
        await fetch(
            `${serverUrl}/maze`
        );

    maze =
        await response.json();
}

async function changeTeam(): Promise<void> {
    if (playerId === null) return;
    const team = (document.getElementById("lobbyTeamSelect") as HTMLSelectElement).value;
    await fetch(`${serverUrl}/lobby/team/${playerId}/${team}`, { method: "POST" });
    await updateLobby();
}

const heldKeys = new Set<string>();

const shellMovementKeys: Record<string, string> = {
    "1": "Straight",
    "2": "Bouncing",
    "3": "Accelerating"
};

let sentDrive = 0;
let sentTurn = 0;


document.addEventListener(
    "keydown",
    async event => {
        if (playerId === null || !gameActive)
            return;

        const key = event.key.toLowerCase();
        if (key === "u") {
            event.preventDefault();

            await fetch(
                `${serverUrl}/undo/${playerId}`,
                {
                    method: "POST"
                }
            );

            return;
        }

         if (key === "q") {
            event.preventDefault();

            await fetch(
                `${serverUrl}/split/${playerId}`,
                {
                    method: "POST"
                });

            return;
        }

        if (key === " ") {
            event.preventDefault();

            await fetch(
                `${serverUrl}/shoot/${playerId}`,
                {
                    method: "POST"
                });

            return;
        }
        

            

        const shellMovement =
            shellMovementKeys[key];

        if (shellMovement) {

            await fetch(
                `${serverUrl}/shell/${playerId}/${shellMovement}`,
                {
                    method: "POST"
                });

            return;
        }

        heldKeys.add(key);

        await sendInput();
    });


document.addEventListener(
    "keyup",
    async event => {
        heldKeys.delete(event.key.toLowerCase());

        await sendInput();
    });


window.addEventListener(
    "blur",
    async () => {
        heldKeys.clear();

        await sendInput();
    });


async function sendInput(force: boolean = false): Promise<void> {

    if (playerId === null)
        return;

    const drive =
        (heldKeys.has("w") ? 1 : 0) -
        (heldKeys.has("s") ? 1 : 0);

    const turn =
        (heldKeys.has("d") ? 1 : 0) -
        (heldKeys.has("a") ? 1 : 0);

    if (!force && drive === sentDrive && turn === sentTurn)
        return;

    sentDrive = drive;
    sentTurn = turn;

    await fetch(
        `${serverUrl}/input/${playerId}/${drive}/${turn}`,
        {
            method: "POST"
        });
}


setInterval(
    () => sendInput(true),
    500
);



function drawMaze(): void {

    if (!maze)
        return;

    for (const wall of maze.walls) {

        const x = wall.position.x * tileSize;
        const y = wall.position.y * tileSize;

        const texture = getWallTexture(wall.type.textureUrl);

        if (texture.complete && texture.naturalWidth > 0) {

            context.drawImage(
                texture,
                x,
                y,
                tileSize,
                tileSize
            );

        } else {

            context.fillStyle = "#4a4f58";

            context.fillRect(
                x,
                y,
                tileSize,
                tileSize
            );
        }
    }
}



function drawTank(player: any, position: RenderPosition): void {

    const centerX = position.x * tileSize;
    const centerY = position.y * tileSize;

    const isAlive = player.tank.isAlive;

    const scale       = player.tank.spriteScale ?? 1.0;
    // const scale = 1.0;
    const aliveColor  = player.tank.colorHex    ?? "#3f8f5f";
    const turretStyle = player.tank.turretStyle ?? "standard";

    const deadColor   = "#3b3530";
    const deadTurret  = "#5a4a3c";

    const bodyWidth    = 16 * scale;
    const bodyHeight   = 12 * scale;
    const turretSize   =  4 * scale;
    const barrelLength = 11 * scale;

    const barrelWidth =
        turretStyle === "wide" ? 4 :
        // turretStyle === "medium" ? 3 :
        turretStyle === "slim" ? 2 : 3;

    context.save();
    context.translate(centerX, centerY);
    context.rotate(position.angle * Math.PI / 180);

    context.fillStyle = isAlive ? aliveColor : deadColor;
    context.fillRect(
        -bodyWidth / 2,
        -bodyHeight / 2,
        bodyWidth,
        bodyHeight
    );

    context.beginPath();
    context.arc(0, 0, turretSize, 0, Math.PI * 2);
    context.fillStyle = isAlive ? lighten(aliveColor) : deadTurret;
    context.fill();

    context.beginPath();
    context.moveTo(0, 0);
    context.lineTo(barrelLength, 0);
    context.strokeStyle = isAlive ? "#d4d4d4" : "#6b6b6b";
    context.lineWidth = barrelWidth;
    context.stroke();

    context.restore();

    if (isAlive && player.tank.shield > 0) {

        context.beginPath();
        context.arc(centerX, centerY, 12 * scale, 0, Math.PI * 2);

        context.strokeStyle = "rgba(90, 160, 255, 0.8)";
        context.lineWidth = 2;
        context.stroke();
    }

    let labelY = centerY - 14 * scale;

    if (!isAlive) {
        drawSkull(centerX, centerY - 18);

        labelY = centerY - 28;
    }

    if (player.id !== playerId) {

        context.fillStyle = "white";
        context.font = "12px Arial";
        context.textAlign = "center";

        const teamSuffix =
        gameMode === "Team" && player.teamId != null
            ? ` (Team ${player.teamId})`
            : "";

        context.fillText(
            `${player.name}${teamSuffix}`.substring(0, 18),
            centerX,
            labelY
        );
    }
}


function lighten(hex: string): string {
    const n = parseInt(hex.slice(1), 16);
    const r = Math.min(255, ((n >> 16) & 0xff) + 40);
    const g = Math.min(255, ((n >> 8)  & 0xff) + 40);
    const b = Math.min(255, ( n        & 0xff) + 40);
    return `rgb(${r},${g},${b})`;
}


function drawSkull(x: number, y: number): void {

    context.fillStyle = "#f2f2f2";

    context.beginPath();
    context.arc(x, y, 6, 0, Math.PI * 2);
    context.fill();

    context.fillRect(x - 4, y + 3, 8, 5);

    context.fillStyle = "#16181d";

    context.beginPath();
    context.arc(x - 2.5, y, 1.8, 0, Math.PI * 2);
    context.arc(x + 2.5, y, 1.8, 0, Math.PI * 2);
    context.fill();

    context.beginPath();
    context.moveTo(x, y + 2);
    context.lineTo(x - 1, y + 4);
    context.lineTo(x + 1, y + 4);
    context.closePath();
    context.fill();

    context.fillRect(x - 2, y + 6, 1, 2);
    context.fillRect(x + 1, y + 6, 1, 2);
}


function drawProjectile(projectile: any, ageSeconds: number): void {

    const centerX =
        (projectile.x + projectile.velocityX * ageSeconds) * tileSize;

    const centerY =
        (projectile.y + projectile.velocityY * ageSeconds) * tileSize;
    const isRocket =
        projectile.kind === "Rocket";

    context.beginPath();

    context.arc(
        centerX,
        centerY,
        isRocket ? 5 : 3,
        0,
        Math.PI * 2
    );

    context.fillStyle =
        isRocket ? "#ff7a2f" : "white";

    context.fill();
}


const boxStyles: Record<string, { fill: string, stroke: string }> = {
    Rocket: { fill: "#c8913a", stroke: "#7a5520" },
    Health: { fill: "#e8e8e8", stroke: "#9a9a9a" },
    Shield: { fill: "#3f7fd6", stroke: "#1f4b8a" },
    Disguise: { fill: "#8a2be2", stroke: "#491692" },
    WeaponUpgrade: { fill: "#e0a800", stroke: "#805c00" }
};


function drawBox(box: any): void {

    const x = box.position.x * tileSize;
    const y = box.position.y * tileSize;

    const centerX = x + tileSize / 2;
    const centerY = y + tileSize / 2;

    const style =
        boxStyles[box.kind] ?? boxStyles.Rocket;

    context.fillStyle = style.fill;

    context.fillRect(
        x + 3,
        y + 3,
        tileSize - 6,
        tileSize - 6
    );

    context.strokeStyle = style.stroke;
    context.lineWidth = 2;

    context.strokeRect(
        x + 3,
        y + 3,
        tileSize - 6,
        tileSize - 6
    );

    if (box.kind === "Health") {

        context.fillStyle = "#d63b3b";

        context.fillRect(centerX - 1.5, centerY - 5, 3, 10);
        context.fillRect(centerX - 5, centerY - 1.5, 10, 3);
    }
    else if (box.kind === "Shield") {

        context.beginPath();
        context.arc(centerX, centerY, 4, 0, Math.PI * 2);

        context.strokeStyle = "white";
        context.lineWidth = 1.5;
        context.stroke();
    }
    else if (box.kind === "Disguise") {

        context.beginPath();
        context.ellipse(centerX, centerY, 7, 4, 0, 0, Math.PI * 2);
        context.fillStyle = "#f2e9ff";
        context.fill();

        context.fillStyle = style.fill;

        context.beginPath();
        context.ellipse(centerX - 3, centerY - 0.5, 1.8, 1.2, 0, 0, Math.PI * 2);
        context.fill();

        context.beginPath();
        context.ellipse(centerX + 3, centerY - 0.5, 1.8, 1.2, 0, 0, Math.PI * 2);
        context.fill();
    }
    else if (box.kind === "WeaponUpgrade") {
    context.fillStyle = "#ffffff";
    context.font = "bold 14px Arial";
    context.textAlign = "center";
    context.textBaseline = "middle";
    context.fillText("+", centerX, centerY);
    }
    else {

        context.beginPath();
        context.moveTo(centerX + 5, centerY);
        context.lineTo(centerX - 4, centerY - 3);
        context.lineTo(centerX - 4, centerY + 3);
        context.closePath();

        context.fillStyle = "#6b3a12";
        context.fill();
    }
}


interface RenderPosition {
    x: number;
    y: number;
    angle: number;
}

const renderPositions =
    new Map<number, RenderPosition>();

let players: any[] = [];
let projectiles: any[] = [];
let boxes: any[] = [];

let projectilesReceivedAt = performance.now();

let lastFrameTime = performance.now();


async function updateGame(): Promise<void> {

    if (playerId === null || !gameActive)
        return;

    const [playersData, projectileData, boxData] =
        await Promise.all([
            fetch(`${serverUrl}/players`).then(r => r.json()),
            fetch(`${serverUrl}/projectiles`).then(r => r.json()),
            fetch(`${serverUrl}/boxes`).then(r => r.json())
        ]);

    players = playersData.players;
    projectiles = projectileData;
    boxes = boxData;

    projectilesReceivedAt = performance.now();

    const me =
        players.find(
            (player: any) => player.id === playerId
        );

    if (me) {
        document.getElementById(
            "weaponName"
        )!.textContent = me.tank.weapon.name;

        document.getElementById(
            "shellName"
        )!.textContent = me.tank.shellMovement;

        document.getElementById(
            "healthValue"
        )!.textContent =
            me.tank.shield > 0
                ? `${me.tank.health} +${me.tank.shield}`
                : `${me.tank.health}`;
    }
}

const zones = [
    // healing: top left
    { x: 0.25, y: 0.25, radius: 2.5, fill: "rgba(0, 200, 0, 0.25)", stroke: "rgba(0, 220, 0, 0.8)" },
    // speed: center
    { x: 0.5, y: 0.5, radius: 2.0, fill: "rgba(0, 150, 255, 0.25)", stroke: "rgba(0, 170, 255, 0.8)" },
    // damaging: bottom right
    { x: 0.75, y: 0.75, radius: 2.0, fill: "rgba(220, 40, 40, 0.25)", stroke: "rgba(240, 60, 60, 0.8)" }
];

function drawZones(): void {

    if (!maze)
        return;

    context.save();
    context.lineWidth = 2;

    for (const zone of zones) {
        context.beginPath();
        context.arc(
            maze.width * zone.x * tileSize,
            maze.height * zone.y * tileSize,
            zone.radius * tileSize,
            0,
            Math.PI * 2
        );

        context.fillStyle = zone.fill;
        context.fill();

        context.strokeStyle = zone.stroke;
        context.stroke();
    }

    context.restore();
}


function updateRenderPosition(player: any, deltaSeconds: number): RenderPosition {

    const tank = player.tank;

    let position =
        renderPositions.get(player.id);

    if (!position ||
        Math.hypot(position.x - tank.x, position.y - tank.y) > 2) {

        position = { x: tank.x, y: tank.y, angle: tank.angle };

        renderPositions.set(player.id, position);
    }

    const blend =
        Math.min(1, deltaSeconds * 15);

    position.x += (tank.x - position.x) * blend;
    position.y += (tank.y - position.y) * blend;

    const angleDifference =
        ((tank.angle - position.angle) % 360 + 540) % 360 - 180;

    position.angle += angleDifference * blend;

    return position;
}


function render(time: number): void {

    const deltaSeconds =
        Math.min((time - lastFrameTime) / 1000, 0.1);

    lastFrameTime = time;

    if (playerId !== null && gameActive) {

        context.clearRect(
            0,
            0,
            canvas.width,
            canvas.height
        );

        drawMaze();
        drawZones();

        for (const box of boxes) {
            drawBox(box);
        }

        const sortedPlayers =
            [...players].sort(
                (a: any, b: any) =>
                    Number(a.tank.isAlive) - Number(b.tank.isAlive)
            );

        for (const player of sortedPlayers) {
            drawTank(
                player,
                updateRenderPosition(player, deltaSeconds)
            );
        }

        const projectileAge =
            Math.min((performance.now() - projectilesReceivedAt) / 1000, 0.1);

        for (const projectile of projectiles) {
            drawProjectile(projectile, projectileAge);
        }
    }

    requestAnimationFrame(render);
}


setInterval(
    updateGame,
    50
);

requestAnimationFrame(render);
