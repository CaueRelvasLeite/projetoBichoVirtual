/*
 * Painel de Automação - 7 relés
 * Funciona em ESP32 e ESP8266 (o código detecta a placa sozinho).
 *
 * 1. Coloque o nome e a senha do seu Wi-Fi abaixo.
 * 2. Envie para a placa pela Arduino IDE.
 * 3. Abra o Monitor Serial (115200) para ver o IP.
 * 4. Digite esse IP no navegador do celular/PC (mesma rede Wi-Fi).
 *
 * Rotas:
 *   /                      -> página com os botões
 *   /status                -> {"reles":[0,1,...]}
 *   /rele?n=0..6&estado=0|1
 *   /todos?estado=0|1
 */

#if defined(ESP32)
  #include <WiFi.h>
  #include <WebServer.h>
  WebServer server(80);
  // Pinos seguros para saída no ESP32
  const int PINOS[7] = {23, 22, 21, 19, 18, 5, 17};
#elif defined(ESP8266)
  #include <ESP8266WiFi.h>
  #include <ESP8266WebServer.h>
  ESP8266WebServer server(80);
  // D0, D1, D2, D5, D6, D7, D4 (D4 = GPIO2, também acende o LED da placa)
  const int PINOS[7] = {16, 5, 4, 14, 12, 13, 2};
#else
  #error "Selecione uma placa ESP32 ou ESP8266"
#endif

// ======= CONFIGURE AQUI =======
const char* WIFI_NOME  = "SEU_WIFI";
const char* WIFI_SENHA = "SUA_SENHA";

// A maioria dos módulos de relé chineses liga com nível BAIXO (LOW).
// Se o seu relé funcionar ao contrário, troque para false.
const bool RELE_ATIVO_EM_LOW = true;
// ==============================

bool estados[7] = {0};

void aplicar(int i) {
  bool nivel = estados[i];
  if (RELE_ATIVO_EM_LOW) nivel = !nivel;
  digitalWrite(PINOS[i], nivel ? HIGH : LOW);
}

void enviarStatus() {
  String json = "{\"reles\":[";
  for (int i = 0; i < 7; i++) {
    json += estados[i] ? "1" : "0";
    if (i < 6) json += ",";
  }
  json += "]}";
  server.sendHeader("Access-Control-Allow-Origin", "*"); // permite abrir a página de outro lugar
  server.sendHeader("Cache-Control", "no-store");
  server.send(200, "application/json", json);
}

const char PAGINA[] PROGMEM = R"rawliteral(
<!DOCTYPE html>
<html lang="pt-BR">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<title>Painel de Automação ESP</title>
<style>
  * { box-sizing: border-box; margin: 0; padding: 0; }

  body {
    min-height: 100vh;
    background: #000;
    background-image:
      radial-gradient(circle at 20% 10%, rgba(80, 80, 255, .08), transparent 40%),
      radial-gradient(circle at 80% 90%, rgba(255, 0, 140, .06), transparent 40%);
    color: #eee;
    font-family: "Segoe UI", Roboto, system-ui, sans-serif;
    padding: 28px 16px 40px;
  }

  header { text-align: center; margin-bottom: 26px; }
  header h1 {
    font-size: clamp(1.5rem, 4vw, 2.2rem);
    letter-spacing: 2px;
    background: linear-gradient(90deg, #00e5ff, #b388ff, #ff4081);
    -webkit-background-clip: text; background-clip: text;
    color: transparent;
  }
  .status {
    display: inline-flex; align-items: center; gap: 8px;
    margin-top: 10px; font-size: .85rem; color: #999;
  }
  .status .dot {
    width: 10px; height: 10px; border-radius: 50%;
    background: #555; transition: .3s;
  }
  .status.online .dot  { background: #00e676; box-shadow: 0 0 10px #00e676; }
  .status.offline .dot { background: #ff1744; box-shadow: 0 0 10px #ff1744; }
  .status.demo .dot    { background: #ffc400; box-shadow: 0 0 10px #ffc400; }

  .grid {
    max-width: 1000px; margin: 0 auto;
    display: grid; gap: 18px;
    grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  }

  /* ---------- Cartão de cada botão ---------- */
  .card {
    --cor: #fff;
    position: relative;
    background: #0d0d0d;
    border: 1px solid #222;
    border-radius: 20px;
    padding: 22px 18px;
    display: flex; flex-direction: column; align-items: center; gap: 14px;
    cursor: pointer; user-select: none;
    transition: transform .15s, border-color .3s, box-shadow .3s, background .3s;
  }
  .card:hover  { transform: translateY(-3px); }
  .card:active { transform: scale(.97); }
  .card.on {
    border-color: var(--cor);
    background: color-mix(in srgb, var(--cor) 10%, #0d0d0d);
    box-shadow: 0 0 18px color-mix(in srgb, var(--cor) 50%, transparent),
                inset 0 0 22px color-mix(in srgb, var(--cor) 15%, transparent);
  }
  .card.loading { opacity: .6; pointer-events: none; }

  .icone {
    width: 70px; height: 70px; border-radius: 50%;
    display: grid; place-items: center;
    font-size: 2rem;
    background: #1a1a1a; border: 2px solid #333;
    filter: grayscale(1) brightness(.6);
    transition: .3s;
  }
  .card.on .icone {
    filter: none;
    border-color: var(--cor);
    box-shadow: 0 0 22px var(--cor);
    background: color-mix(in srgb, var(--cor) 25%, #111);
  }

  .nome { font-weight: 600; font-size: 1.05rem; text-align: center; }
  .estado {
    font-size: .75rem; font-weight: 700; letter-spacing: 2px;
    color: #666; transition: .3s;
  }
  .card.on .estado { color: var(--cor); text-shadow: 0 0 8px var(--cor); }

  /* Chave liga/desliga */
  .switch {
    width: 64px; height: 32px; border-radius: 32px;
    background: #2a2a2a; position: relative; transition: .3s;
    border: 1px solid #333;
  }
  .switch::after {
    content: ""; position: absolute; top: 3px; left: 3px;
    width: 24px; height: 24px; border-radius: 50%;
    background: #888; transition: .3s;
  }
  .card.on .switch { background: var(--cor); border-color: var(--cor); }
  .card.on .switch::after { left: 35px; background: #fff; }

  /* ---------- Botões gerais ---------- */
  .acoes {
    max-width: 1000px; margin: 28px auto 0;
    display: flex; gap: 14px; justify-content: center; flex-wrap: wrap;
  }
  .btn {
    padding: 12px 26px; border-radius: 30px; border: 2px solid;
    background: transparent; font-weight: 700; font-size: .95rem;
    cursor: pointer; letter-spacing: 1px; transition: .25s;
  }
  .btn.ligar    { color: #00e676; border-color: #00e676; }
  .btn.desligar { color: #ff1744; border-color: #ff1744; }
  .btn.ligar:hover    { background: #00e676; color: #000; box-shadow: 0 0 18px #00e676; }
  .btn.desligar:hover { background: #ff1744; color: #000; box-shadow: 0 0 18px #ff1744; }

  /* Configuração do IP (útil quando a página é aberta fora do ESP) */
  details {
    max-width: 420px; margin: 28px auto 0; color: #888; font-size: .85rem;
    text-align: center;
  }
  details summary { cursor: pointer; }
  .cfg { display: flex; gap: 8px; margin-top: 10px; }
  .cfg input {
    flex: 1; padding: 9px 12px; border-radius: 10px;
    background: #111; border: 1px solid #333; color: #eee;
  }
  .cfg button {
    padding: 9px 14px; border-radius: 10px; border: none;
    background: #b388ff; color: #000; font-weight: 700; cursor: pointer;
  }
</style>
</head>
<body>

<header>
  <h1>⚡ PAINEL DE AUTOMAÇÃO</h1>
  <div class="status" id="status"><span class="dot"></span><span id="statusTxt">Conectando...</span></div>
</header>

<main class="grid" id="grid"></main>

<div class="acoes">
  <button class="btn ligar"    onclick="todos(1)">LIGAR TODOS</button>
  <button class="btn desligar" onclick="todos(0)">DESLIGAR TODOS</button>
</div>

<details>
  <summary>⚙ Configurar IP do ESP</summary>
  <div class="cfg">
    <input id="ip" placeholder="ex: 192.168.0.50 (vazio = mesmo endereço)">
    <button onclick="salvarIP()">Salvar</button>
  </div>
</details>

<script>
  // ====== Edite nomes, ícones e cores dos 7 botões aqui ======
  const RELES = [
    { nome: "Sala",       icone: "💡", cor: "#00e5ff" },
    { nome: "Cozinha",    icone: "🍳", cor: "#ff9100" },
    { nome: "Quarto",     icone: "🛏️", cor: "#d500f9" },
    { nome: "Ventilador", icone: "🌀", cor: "#00e676" },
    { nome: "Garagem",    icone: "🚗", cor: "#ffea00" },
    { nome: "Jardim",     icone: "🌿", cor: "#76ff03" },
    { nome: "Tomada",     icone: "🔌", cor: "#ff1744" },
  ];

  let estados = new Array(RELES.length).fill(0);
  let ipSalvo = localStorage.getItem("espIP") || "";
  // Aberta direto do arquivo (file://) e sem IP => modo demonstração
  let modoDemo = location.protocol === "file:" && !ipSalvo;

  document.getElementById("ip").value = ipSalvo;

  function base() { return ipSalvo ? "http://" + ipSalvo : ""; }

  function setStatus(tipo, txt) {
    document.getElementById("status").className = "status " + tipo;
    document.getElementById("statusTxt").textContent = txt;
  }

  // Monta os cartões
  const grid = document.getElementById("grid");
  RELES.forEach((r, i) => {
    const c = document.createElement("div");
    c.className = "card";
    c.id = "card" + i;
    c.style.setProperty("--cor", r.cor);
    c.innerHTML = `
      <div class="icone">${r.icone}</div>
      <div class="nome">${r.nome}</div>
      <div class="switch"></div>
      <div class="estado">DESLIGADO</div>`;
    c.onclick = () => alternar(i);
    grid.appendChild(c);
  });

  function desenhar() {
    estados.forEach((e, i) => {
      const c = document.getElementById("card" + i);
      c.classList.toggle("on", !!e);
      c.querySelector(".estado").textContent = e ? "LIGADO" : "DESLIGADO";
    });
  }

  async function chamar(url) {
    const resp = await fetch(base() + url, { cache: "no-store" });
    if (!resp.ok) throw new Error("HTTP " + resp.status);
    const dados = await resp.json();          // { "reles": [0,1,0,...] }
    estados = dados.reles;
    setStatus("online", "ESP conectado");
    desenhar();
  }

  async function alternar(i) {
    const novo = estados[i] ? 0 : 1;
    if (modoDemo) { estados[i] = novo; desenhar(); return; }
    const c = document.getElementById("card" + i);
    c.classList.add("loading");
    try { await chamar(`/rele?n=${i}&estado=${novo}`); }
    catch (e) { setStatus("offline", "Sem conexão com o ESP"); }
    c.classList.remove("loading");
  }

  async function todos(v) {
    if (modoDemo) { estados.fill(v); desenhar(); return; }
    try { await chamar(`/todos?estado=${v}`); }
    catch (e) { setStatus("offline", "Sem conexão com o ESP"); }
  }

  async function atualizar() {
    if (modoDemo) { setStatus("demo", "Modo demonstração (sem ESP)"); return; }
    try { await chamar("/status"); }
    catch (e) { setStatus("offline", "Sem conexão com o ESP"); }
  }

  function salvarIP() {
    ipSalvo = document.getElementById("ip").value.trim();
    localStorage.setItem("espIP", ipSalvo);
    modoDemo = location.protocol === "file:" && !ipSalvo;
    atualizar();
  }

  desenhar();
  atualizar();
  setInterval(atualizar, 3000); // mantém sincronizado se outro celular mudar algo
</script>
</body>
</html>
)rawliteral";

void rotaPagina() { server.send_P(200, "text/html", PAGINA); }

void rotaRele() {
  int n = server.arg("n").toInt();
  if (n < 0 || n > 6 || !server.hasArg("estado")) {
    server.send(400, "text/plain", "parametros invalidos");
    return;
  }
  estados[n] = server.arg("estado").toInt() == 1;
  aplicar(n);
  Serial.printf("Rele %d -> %s\n", n + 1, estados[n] ? "LIGADO" : "DESLIGADO");
  enviarStatus();
}

void rotaTodos() {
  bool v = server.arg("estado").toInt() == 1;
  for (int i = 0; i < 7; i++) { estados[i] = v; aplicar(i); }
  enviarStatus();
}

void setup() {
  Serial.begin(115200);
  for (int i = 0; i < 7; i++) {
    pinMode(PINOS[i], OUTPUT);
    aplicar(i); // começa tudo desligado
  }

  WiFi.mode(WIFI_STA);
  WiFi.begin(WIFI_NOME, WIFI_SENHA);
  Serial.print("Conectando ao Wi-Fi");
  while (WiFi.status() != WL_CONNECTED) { delay(500); Serial.print("."); }
  Serial.println();
  Serial.print("Pronto! Abra no navegador: http://");
  Serial.println(WiFi.localIP());

  server.on("/", rotaPagina);
  server.on("/status", enviarStatus);
  server.on("/rele", rotaRele);
  server.on("/todos", rotaTodos);
  server.onNotFound([]() { server.send(404, "text/plain", "Nao encontrado"); });
  server.begin();
}

void loop() {
  server.handleClient();
}
