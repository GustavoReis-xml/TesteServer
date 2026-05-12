const express = require('express');

const app = express();
const httpPort = 80;

// Configuração para ler dados de formulários e JSON (Útil para APIs futuras)
app.use(express.json());
app.use(express.urlencoded({ extended: true }));

// ==========================================
// 1. O ESPIONADOR DE REQUISIÇÕES (HTTP)
// Mostra tudo que o jogo tenta baixar da Web
// ==========================================
app.use((req, res, next) => {
    console.log(`[🌐 JOGO PEDIU HTTP]: ${req.method} ${req.url}`);
    next();
});

// ==========================================
// 2. MOCK DA API DA QQ (A Catraca do Admin)
// ==========================================
app.get('/qqapi/GameGetMsgFromadmin.aspx', (req, res) => {
    // O jogo espera o formato "IDs|Processos|MD5s"
    res.send("||");
});

// ==========================================
// 3. AS ROTAS ANTIGAS DO LAUNCHER (Opcional, mas bom manter)
// ==========================================
app.all('/portal/triggerun/api/', (req, res) => {
    const action = req.query.action || req.body.action;

    if (action === 'servers') {
        return res.json({
            result: true, error: "",
            servers: [{ id: 1, name: "Servidor Local", status: "ONLINE" }],
            banner1uri: "", banner2uri: "", status: "CDN e API Ativos!", build: "STEAM",
            open_msg: "", open_url: "", auto_login: true, upgrade_req: false
        });
    }

    if (action === 'launcher') {
        return res.json({ result: true, error: "", command: "teste" });
    }

    res.json({ result: false, error: "Ação desconhecida" });
});

// ==========================================
// 4. O CDN PROXY (Evitar travamento nos 403)
// ==========================================
const http = require('http');

// Proxy para o CDN (Assets do jogo)
app.use(['/res', '/scene'], (req, res) => {
    // Detecta se é /res ou /scene para montar a URL correta do CDN
    const basePath = req.baseUrl; // /res ou /scene
    const cdnUrl = `http://trig.2cdn.xyz/TRIG/res1${basePath}${req.url}`;
    console.log(`[📦 ASSET] Baixando do CDN: ${basePath}${req.url}`);

    const options = {
        headers: {
            'User-Agent': 'UnityPlayer/5.5.4f1 (UnityWebRequest/1.0, libcurl/7.51.0-DEV)',
            'Accept': '*/*',
            'Referer': 'http://trig.2cdn.xyz/TRIG/res1/',
            'X-Unity-Version': '5.5.4f1',
            'Connection': 'keep-alive'
        }
    };

    http.get(cdnUrl, options, (cdnRes) => {
        if (cdnRes.statusCode === 200) {
            res.set(cdnRes.headers);
            cdnRes.pipe(res);
        } else {
            console.error(`[❌ CDN ERRO]: ${cdnRes.statusCode} para ${cdnUrl}`);
            res.status(cdnRes.statusCode).end();
        }
    }).on('error', (err) => {
        console.error(`[❌ CDN FALHA]: ${err.message}`);
        res.status(500).end();
    });
});


// ==========================================
// 5. PASTAS ESTÁTICAS LOCAIS (Opcional)
// ==========================================
app.use(express.static('public'));

// ==========================================
// INICIANDO O SERVIDOR WEB (Porta 80)
// ==========================================
app.listen(httpPort, () => {
    console.log(`===================================================`);
    console.log(`[🚀 API/CDN INICIADO] Rodando em http://127.0.0.1:${httpPort}`);
    console.log(`===================================================`);
});

// ==========================================
// 5. O CÉREBRO DO JOGO (Servidor TCP Sockets - Porta 7777)
// ==========================================
const net = require('net');
const tcpPort = 7777;

// Traduz Número para Alfabeto da Unity (Usado para Enviar)
function encodeInt(number) {
    if (number === 0) return "0";
    const chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ_`abcdefghijklmnopqrstuvwxyz";
    let res = "";
    let num = Math.abs(number);
    while (num > 0) {
        res = chars[num % 64] + res;
        num = Math.floor(num / 64);
    }
    return (number < 0 ? "-" : "") + res;
}

// Traduz Alfabeto da Unity para Número Normal (Usado para Ler)
function decodeInt(str) {
    const chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ_`abcdefghijklmnopqrstuvwxyz";
    if (!str || str === "") return 0;
    let s = str.toString();
    if (s.startsWith("'") && s.endsWith("'")) s = s.slice(1, -1);
    let neg = false;
    if (s[0] === '-') { neg = true; s = s.substring(1); }
    let num = 0;
    for (let i = 0; i < s.length; i++) {
        let val = chars.indexOf(s[i]);
        if (val !== -1) num = num * 64 + val;
    }
    return neg ? -num : num;
}

// Decodificador de Strings Hex do Unity (Fun.DecodingUTF8)
function decodeHex(s) {
    if (!s || typeof s !== 'string') return "";
    let str = s;
    if (str.startsWith("'") && str.endsWith("'")) str = str.slice(1, -1);
    try {
        // Se for um hex válido
        if (/^[0-9a-fA-F]+$/.test(str)) {
            return Buffer.from(str, 'hex').toString('utf8');
        }
        return str;
    } catch (e) {
        return str;
    }
}

// Codificador de Strings Hex do Unity
function encodeHex(s) {
    if (!s) return "''";
    return Buffer.from(s, 'utf8').toString('hex');
}

// Helper para enviar pacotes com atraso (Simula latência e evita sobrecarga)
function logPacket(type, direction, data) {
    if (!data || typeof data !== 'string') return;
    // Tenta capturar o ID da mensagem no formato (ID,...)
    const idMatch = data.match(/\(([0-9A-Z_`a-z-]+),/);
    const idStr = idMatch ? idMatch[1] : '??';
    let idLabel = idStr;
    try {
        const idNum = decodeInt(idStr);
        idLabel = `${idNum} (${idStr})`;
    } catch (e) { }

    console.log(`[${type}] ${direction === 'IN' ? '⬅️' : '➡️'} ID: ${idLabel} | DATA: ${data.trim().substring(0, 150)}...`);
}

async function sendPacket(socket, data, delay = 0) {
    if (delay > 0) await new Promise(r => setTimeout(r, delay));
    if (socket && !socket.destroyed) {
        socket.write(data);
        logPacket(socket.socketType || 'HALL', 'OUT', data);
    }
}

// Constantes de Pacotes (IDs convertidos para Alfabeto Unity)
const p80001 = encodeInt(80001);
const s90001 = encodeInt(90001);
const s90002 = encodeInt(90002);
const s90004 = encodeInt(90004);
const s90008 = encodeInt(90008);
const p10001_spawn = encodeInt(10001);
const p1304 = encodeInt(1304);

// Parser para as listas do Unity: (item1,item2,(subitem1,subitem2))
// Converte a string do Unity em um Array do JavaScript
function parseArrayList(str) {
    if (!str) return [];
    str = str.trim();
    // Se não começa com (, envolvemos para processar como uma lista de um item
    let content = str;
    if (str.startsWith('(') && str.endsWith(')')) {
        content = str.slice(1, -1);
    }

    let result = [];
    let current = "";
    let depth = 0;
    let inQuotes = false;

    for (let i = 0; i < content.length; i++) {
        const char = content[i];
        if (char === "'" && (i === 0 || content[i - 1] !== "\\")) inQuotes = !inQuotes;
        if (!inQuotes) {
            if (char === "(") depth++;
            if (char === ")") depth--;
            if (char === "," && depth === 0) {
                result.push(parseValue(current));
                current = "";
                continue;
            }
        }
        current += char;
    }
    if (current.trim() !== "") result.push(parseValue(current));
    return result;
}

function parseValue(val) {
    val = val.trim();
    if (val === "()") return [];
    if (val.startsWith("(") && val.endsWith(")")) return parseArrayList(val);
    if (val.startsWith("'") && val.endsWith("'")) return val.slice(1, -1);
    if (!isNaN(val) && val !== "") return parseInt(val);
    // Tenta decodificar se for um ID (letras)
    if (/^[0-9A-Z_`a-z-]+$/.test(val)) return decodeInt(val);
    return val;
}

// Codifica string para o formato UTF8 que a Unity espera
// Fun.EncodingUTF8 no C#: cada byte convertido para HEX (base 16) e CONCATENADO sem separador
// Ex: "Admin" → bytes [65,100,109,105,110] → hex "41646d696e"
function encodingUTF8(str) {
    const bytes = Buffer.from(str, 'utf8');
    return Array.from(bytes).map(b => b.toString(16).padStart(2, '0')).join('');
}

// Nome do jogador — usado em todos os payloads
const PLAYER_NAME = 'Admin';
const PLAYER_NAME_ENC = encodingUTF8(PLAYER_NAME);
let inMatch = false;
let currentRoom = null; // Estado da sala personalizada

// Mapeamento de Mapas (baseado em fbset.xml)
const MAP_CONFIG = {
    5205: { name: 'xinshouyindao_3', type: 8 }, // Tutorial
    5202: { name: 'bachang_baxi', type: 6 },     // Treino (Área de Treino)
    5204: { name: 'jiaodouchang_02_3', type: 7 }, // Kinghall
    5010: { name: 'dz_jjc', type: 7 },           // Pharaoh's
    5030: { name: 'wudingzhengduo_baked_3_xiugai', type: 3 }, // Cloud Rooftop
    5074: { name: 'shuiba_smc_3_xiugai', type: 3 }, // Barranca Dam
};
let lastMapId = 5205;
let lastMapName = 'xinshouyindao_3';

const tcpServer = net.createServer((socket) => {
    let socketType = "DESCONHECIDO";
    socket.isEncrypted = false;

    console.log(`\n========================================`);
    console.log(`[🟢 NOVA CONEXÃO ABERTA] IP: ${socket.remoteAddress}`);
    console.log(`========================================`);

    socket.write("B1A_6CDA_GEMINI");

    socket.on('data', (data) => {
        let textoRecebido = "";

        if (socket.isEncrypted) {
            let decrypted = Buffer.alloc(data.length);
            for (let i = 0; i < data.length; i++) {
                let step1 = data[i] ^ 173;
                let step2 = step1 - 37;
                if (step2 < 0) step2 += 256;
                decrypted[i] = step2 ^ 227;
            }
            textoRecebido = decrypted.toString('utf8');
        } else {
            textoRecebido = data.toString('utf8');
        }

        if (textoRecebido.includes("LoginUser")) socketType = "LOGIN";
        if (textoRecebido.includes("HallUser")) socketType = "LOBBY";
        if (textoRecebido.includes("PlayerUser")) socketType = "SCENE";

        socket.socketType = socketType;
        logPacket(socketType, 'IN', textoRecebido);

        // --- CENA 1: TENTATIVA DE LOGIN ---
        if (socketType === "LOGIN" && textoRecebido.includes("NGOL")) {
            console.log(`[🔐 LOGIN] Autenticando...`);
            socket.isEncrypted = true;
            const portEncoded = encodeInt(7777);
            socket.write(`cLoginUser:1,('OnLoginOK',1,1,'Admin',('127.0.0.1',${portEncoded},'HallGroup'))\n`);
        }

        // --- CENA 2: ENTRANDO NO SALÃO (LOBBY) ---
        else if (socketType === "LOBBY" && textoRecebido.includes("NGOL")) {
            console.log(`[🏰 LOBBY] Carregando a tela principal...`);
            socket.isEncrypted = true;
            socket.write(`mHallUser:1\n`);



            // Fila de pacotes a enviar, cada um com seu delay
            const sendQueue = async () => {
                console.log(`[📤 LOBBY] Injetando dados do jogador...`);

                // ══════════════════════════════════════
                // PACOTE 1: Dados do Jogador (1301)
                // ══════════════════════════════════════
                const arr0 = `(1,'${PLAYER_NAME_ENC}',1,1,1,1,${encodeInt(99)},${encodeInt(9999)},1,0,0,0,0,0,'2024/01/01 12:00:00',0,0,0,0,0,0,0,0,-1,(),0,0,0,0,0,0)`;
                // Moedas: Gold, Gold_Bind, Gems, Gems_Bind, VIP, VIP_Gold, SkinChip, EmoteChip, MatchMoney...
                const wealth = encodeInt(999999);
                const arr1 = `(${wealth},${wealth},${wealth},0,${encodeInt(10)},0,${wealth},${wealth},${wealth},0,${wealth},0,0,0)`;
                const arr6 = `((),(),())`;
                const arr7 = `(0,1,0,(0))`;
                const arr8 = `((),'',0,${encodeInt(100)},(),(),(),())`;
                const arr9 = `(0,0,0,0,0,0,0,0,0,0)`;
                const arr13 = `('','','','','','','','','','','','','','','')`;
                const arr15 = `(0,0,0,0,0,0,0,0,0,0,0,0,0,0,())`;
                const arr16 = `()`;
                const szMsg = `(${arr0},${arr1},(),(),(),(),${arr6},${arr7},${arr8},${arr9},(),(),(),${arr13},(),${arr15},${arr16},(),(),())`;
                await sendPacket(socket, `e1:SendMsgToHallClient,(KL,${szMsg})\n`, 1000);

                // ══════════════════════════════════════
                // PACOTE 2: Configurações de Áudio (3010001)
                // ══════════════════════════════════════
                const porta3010001 = encodeInt(3010001);
                await sendPacket(socket, `e1:SendMsgToHallClient,(${porta3010001},('','','','',''))\n`, 200);

                // ══════════════════════════════════════
                // PACOTE 3: Lista de Heróis (1306 → 12002)
                // ══════════════════════════════════════
                const porta1306 = encodeInt(1306);
                const respostaHerois = encodeInt(12002);
                const heroIds = [1003, 1005, 1006, 1015, 1016, 1017, 1021, 1022, 1023, 1024, 1025, 1026, 1027, 1028, 1031, 1032, 1033, 1034, 1035, 1036, 1037, 2000];
                const heroDataArray = heroIds.map(id => `${encodeInt(id)},(1,0,1,'2099/01/01 12:00:00',0,(),(),(),(),(),0,1,1,1,1,0)`).join(',');
                await sendPacket(socket, `e1:SendMsgToHallClient,(${porta1306},(${respostaHerois},(${heroDataArray})))\n`, 200);

                // ══════════════════════════════════════
                // PACOTE 4: FCM Anti-Vício (1307 → 13001)
                // ══════════════════════════════════════
                const porta1307 = encodeInt(1307);
                const fcmSubCmd = encodeInt(13001);
                await sendPacket(socket, `e1:SendMsgToHallClient,(${porta1307},(${fcmSubCmd},(0,0,0)))\n`, 200);



                // ══════════════════════════════════════
                // PACOTE 5: Atividades (16100 → 16101) - Abre os Mapas
                // ══════════════════════════════════════
                // Atividade Tipo 41 e 42 abrem os mapas no ActivityManager.cs
                const act41 = `(1,0,41,1,'2024/01/01 12:00:00','2099/01/01 12:00:00',(),0,0,0,0)`;
                const act42 = `(2,0,42,1,'2024/01/01 12:00:00','2099/01/01 12:00:00',(),0,0,0,0)`;
                const porta16100 = encodeInt(16100);
                const s16101 = encodeInt(16101);
                // ESTRUTURA: (ID_16100, (SubID_16101, (Lista_Atividades, Data_Inicio, Data_Merge)))
                await sendPacket(socket, `e1:SendMsgToHallClient,(${porta16100},(${s16101},((${act41},${act42}),'2024/01/01 12:00:00','2024/01/01 12:00:00')))\n`, 200);

                console.log(`[✅ LOBBY] Todos os pacotes de inicialização enviados!`);
            };
            sendQueue().catch(err => console.error('[❌ ERRO no envio de pacotes]', err));
        }

        // --- CENA 3: JOGADOR CLICANDO EM BOTÕES ---
        else if (socketType === "LOBBY" && textoRecebido.includes("SendMsgToHallServer")) {
            const match = textoRecebido.match(/SendMsgToHallServer,\(([^,]+),(.+)\)\s*$/);
            if (match) {
                const cmdId = decodeInt(match[1]); // Traduz a letra para número
                const args = match[2]; // Dados brutos do comando

                // Ignora logs de erro e Heartbeat (Ping) para não sujar o terminal
                if (cmdId !== 2110 && cmdId !== 100001) {
                    let logName = "AÇÃO";
                    if (cmdId === 1307) logName = "ANTI-VÍCIO (FCM)";
                    if (cmdId === 5030) logName = "INICIAR PARTIDA";
                    if (cmdId === 5032) logName = "CONFIRMAÇÃO DE MAPA";
                    if (cmdId === 70000) logName = "LOJA (SHOP)";

                    console.log(`[🕹️ JOGO PEDIU ${logName}] ID: ${cmdId} | DADOS: ${args}`);
                }

                // ==========================================
                // 💬 CHAT / COMANDOS (ID 1006)
                // ==========================================
                if (cmdId === 1006) {
                    const chatData = parseArrayList(args);
                    const channel = chatData[0];
                    const msgEnc = chatData[1];
                    const msg = decodeHex(msgEnc);
                    console.log(`[💬 CHAT] Canal: ${channel} | Mensagem: ${msg}`);

                    // 1. Processar Comandos
                    if (msg.startsWith('/')) {
                        const parts = msg.split(' ');
                        const command = parts[0].toLowerCase();
                        const val = parts[1] ? parseInt(parts[1]) : 999999;
                        const valEnc = encodeInt(val);

                        const moneyList = `(${valEnc},${valEnc},${valEnc},0,${encodeInt(10)},0,${valEnc},${valEnc},${valEnc},0,${valEnc},0,0,0)`;
                        
                        if (command === '/gold' || command === '/gem' || command === '/money') {
                            socket.write(`e1:SendMsgToHallClient,(${encodeInt(10025)},(0,${moneyList}))\n`);
                            console.log(`[💰 MOEDA] Riqueza injetada: ${val}`);
                            
                            const sysMsg = encodeHex(`Comando aplicado! Riqueza de ${val} injetada.`);
                            socket.write(`e1:SendMsgToHallClient,(${encodeInt(1006)},(8,'system','${sysMsg}','','',${encodeInt(0)},${encodeInt(0)},${encodeInt(0)},()))\n`);
                        }
                    } else {
                        // Eco de Chat - Adicionado aspas para evitar que o cliente trate HEX como número
                        const p1006 = encodeInt(1006);
                        socket.write(`e1:SendMsgToHallClient,(${p1006},(${channel},'${PLAYER_NAME_ENC}','${msgEnc}','','',${encodeInt(0)},${encodeInt(0)},${encodeInt(0)},()))\n`);
                    }
                }

                // ==========================================
                // 🛒 LOJA (ID 70000)
                // ==========================================
                // ==========================================
                // 🛒 LOJA (ID 70000)
                // ==========================================
                if (cmdId === 70000) {
                    const shopData = parseArrayList(args);
                    const subId = shopData[0];
                    const subArgs = shopData[1];
                    console.log(`[🛒 LOJA] SubCmd: ${subId} | Dados: ${JSON.stringify(subArgs)}`);

                    if (subId === 70001 || subId === 70013) { // COMPRAR ou GESTO/PRESENTE (H5l)
                        const buyParams = subArgs;
                        const shopId = buyParams[0];
                        const count = buyParams[1];
                        console.log(`[🛒 LOJA] Compra detectada: Item ${shopId} x${count}`);

                        // Enviar OnBuyItemOk (70009)
                        const p70000 = encodeInt(70000);
                        const p70009 = encodeInt(70009);
                        socket.write(`e1:SendMsgToHallClient,(${p70000},(${p70009},(${shopId},${count},0,0)))\n`);
                        
                        const sysMsg = encodingUTF8(`Compra realizada com sucesso!`);
                        socket.write(`e1:SendMsgToHallClient,(${encodeInt(1006)},(8,'system','${sysMsg}','','',${encodeInt(0)},${encodeInt(0)},${encodeInt(0)},()))\n`);
                    }
                }

                // ==========================================
                // 🎒 SISTEMA DE INVENTÁRIO E HERÓIS (ID 1306)
                // ==========================================
                if (cmdId === 1306) {
                    const heroData = parseArrayList(args);
                    const subCmdId = heroData[0];
                    const porta1306 = encodeInt(1306);

                    // 11002: Lista de Heróis
                    if (subCmdId === 11002) {
                        console.log(`[🎒 INVENTÁRIO] Lista de Heróis solicitada`);
                        const respostaHerois = encodeInt(12002);
                        const heroIds = [1003, 1005, 1006, 1015, 1016, 1017, 1021, 1022, 1023, 1024, 1025, 1026, 1027, 1028, 1031, 1032, 1033, 1034, 1035, 1036, 1037];
                        const heroDataArray = heroIds.map(id => `${encodeInt(id)},(1,0,1,'2099/01/01 12:00:00',0,(),(),(),(),(),0,1,1,1,1,0)`).join(',');
                        socket.write(`e1:SendMsgToHallClient,(${porta1306},(${respostaHerois},(${heroDataArray})))\n`);
                    }
                    // 12009: Mudar Equipamento
                    else if (subCmdId === 12009) {
                        const params = heroData[1];
                        const heroId = params[0];
                        const type = params[1];
                        const itemId = params[2];
                        console.log(`[👕 EQUIPE] Herói ${heroId} | Tipo ${type} | ID ${itemId}`);
                        const p12009 = encodeInt(12009);
                        socket.write(`e1:SendMsgToHallClient,(${porta1306},(${p12009},(${heroId},${type},${itemId},0)))\n`);
                    }
                    // 12001 / 12007: Desbloquear Herói / Skin / Item
                    else if (subCmdId === 12001 || subCmdId === 12007) {
                        const params = heroData[1];
                        const heroId = params[0];
                        const type = params[1];
                        const itemId = params[2];
                        console.log(`[🎒 DESBLOQUEIO] Herói ${heroId} | Tipo ${type} | ID ${itemId}`);

                        const p12008 = encodeInt(12008);
                        const p12006 = encodeInt(12006);
                        
                        // 1. Confirma o desbloqueio
                        socket.write(`e1:SendMsgToHallClient,(${porta1306},(${p12008},(${heroId},${type},${itemId},'money')))\n`);
                        
                        // 2. Envia atualização forçada do herói (12006)
                        const heroInfo = `(1,0,1,'2099/01/01 12:00:00',0,(),(),(),(),(),0,${encodeInt(itemId)},${encodeInt(itemId)},1,1,0)`;
                        socket.write(`e1:SendMsgToHallClient,(${porta1306},(${p12006},(${heroId},${heroInfo})))\n`);

                        const sysMsg = encodingUTF8(`Item ${itemId} desbloqueado!`);
                        socket.write(`e1:SendMsgToHallClient,(${encodeInt(1006)},(8,'system','${sysMsg}','','',${encodeInt(0)},${encodeInt(0)},${encodeInt(0)},()))\n`);
                    }
                    // Notificações de Status
                    else if ([12013, 12014, 12015].includes(subCmdId)) {
                        socket.write(`e1:SendMsgToHallClient,(${porta1306},(${encodeInt(subCmdId)},()))\n`);
                    }
                    else {
                        console.log(`[🎒 INVENTÁRIO] SubCmd: ${subCmdId} | Dados: ${JSON.stringify(heroData[1])}`);
                    }
                }

                // ==========================================
                // 💓 HEARTBEAT / PING (ID 100001)
                // ==========================================
                if (cmdId === 100001) {
                    const porta100001 = encodeInt(100001);
                    socket.write(`e1:SendMsgToHallClient,(${porta100001},((0),(0),(0)))\n`);
                }

                // ==========================================
                // 🛡️ ANTI-VÍCIO / FCM (ID 1307)
                // ==========================================
                if (cmdId === 1307) {
                    if (!socket.destroyed) socket.write(`e1:SendMsgToHallClient,(${encodeInt(1307)},(${encodeInt(13001)},(0,0,0)))\n`);
                }

                // ==========================================
                // 🎓 ENTRAR NO TREINAMENTO (ID 5030) ou TUTORIAL (ID 5032)
                // Responde com 80001/90001 (match start) E
                // depois 1304 (conexão da cena) para avançar
                // ==========================================
                if (cmdId === 5030 || cmdId === 5032) {
                    if (inMatch) {
                        console.log(`[🕹️ PARTIDA] Ignorando - já em partida.`);
                        return;
                    }
                    inMatch = true;
                    currentRoom = null; // Limpa qualquer estado de sala anterior
                    console.log(`[🕹️ PARTIDA] Iniciando sequência para ${cmdId === 5032 ? 'TUTORIAL' : 'TREINO'}...`);

                    const heroId = 1015;
                    const heroIdEnc = encodeInt(heroId);
                    const zero = encodeInt(0);
                    const one = encodeInt(1);
                    const ninetyNine = encodeInt(99);

                    // Prerogative Lobby: [0]=num, [1]=num2, [2]=num3, [3]=num4, [4]=sMyPF_Name, [5]=id, [6]=data, [7]=state
                    const prerogativeLobby = `(${one},${one},${one},${one},'${PLAYER_NAME_ENC}',${zero},'',${zero})`;

                    // HeroInfo Sub-item (16 campos): Lvl, Exp, State, Time, Chip, Award, Skin, Weapon, Emotion, Pose, ?, UseSkin, UseWeapon, UseEmote, UsePose, Gift
                    const heroInfo = `(${one},${zero},${one},'',${zero},(),(),(),(),(),${zero},${heroIdEnc},${one},${one},${one},${zero})`;

                    // UserData (20 campos): nick, lvl, avator, shili, ready, sex, heroid, cid, autoid, chsok, face, server, team, heroinfo, netid, mijoin, ?, captain, qqdata, skydata
                    const userData = `('${PLAYER_NAME_ENC}',${ninetyNine},${one},${one},${one},${one},${heroIdEnc},${one},${one},${one},${one},'Local',${zero},(${heroIdEnc},${heroInfo}),${one},${zero},${zero},${one},${prerogativeLobby},())`;
                    const userList = `('${PLAYER_NAME_ENC}',${userData})`;

                    // 5202 é a Área de Treino (bachang_baxi)
                    const mapIdVal = cmdId === 5032 ? 5205 : 5202;
                    const mapConf = MAP_CONFIG[mapIdVal] || { name: 'xinshouyindao_3', type: 8 };

                    lastMapId = mapIdVal;
                    lastMapName = mapConf.name;

                    const mapIdEnc = encodeInt(mapIdVal);
                    const mapTypeEnc = encodeInt(mapConf.type);
                    const mapName = mapConf.name;
                    const startTime = '2024/01/01 12:00:00';

                    // 90001: szNetMsg = [90001, userList, scnId, mapType, mapName, time, isChangeHero, starttime, matchType, teamVoice]
                    const matchMsg = `(${s90001},${userList},${mapIdEnc},${mapTypeEnc},'${mapName}',${encodeInt(60)},${one},'${startTime}',${zero},${zero})`;

                    (async () => {
                        // 1. Envia Match Success (80001 -> 90001) -> Abre SelectHero e FECHA LOBBY
                        await sendPacket(socket, `e1:SendMsgToHallClient,(${p80001},${matchMsg})\n`, 400);

                        // 2. Dados da Seleção (80001 -> 90002) -> Popula heróis
                        await sendPacket(socket, `e1:SendMsgToHallClient,(${p80001},(${s90002},'${PLAYER_NAME_ENC}',${userData}))\n`, 400);

                        // 3. Mostrar Loading Screen (80001 -> 90004)
                        await sendPacket(socket, `e1:SendMsgToHallClient,(${p80001},(${s90004}))\n`, 400);

                        // 4. Iniciar Partida (80001 -> 90008) -> Fecha SelectHero e inicia carregamento 100%
                        await sendPacket(socket, `e1:SendMsgToHallClient,(${p80001},(${s90008},${one},${one}))\n`, 400);

                        // 5. Troca de cena (1304) -> Conecta no servidor de cena
                        setTimeout(() => {
                            socket.write(`e1:SendMsgToHallClient,(${p1304},(${one},'${PLAYER_NAME_ENC}','127.0.0.1',${encodeInt(7777)},'SceneGroup',${one}))\n`);
                            console.log(`[🌍 CENA] Link enviado!`);
                        }, 2000);
                    })();
                }

                // ==========================================
                // 🏟️ MATCH PROTOCOL (ID 80001) - Do cliente
                // O cliente envia confirmações de partida
                // ==========================================
                if (cmdId === 80001) {
                    const subMatch = args.match(/^\(([^,)]+)/);
                    if (subMatch) {
                        const subCmd = decodeInt(subMatch[1]);
                        console.log(`[🏟️ MATCH CLIENT] SubCmd: ${subCmd}`);
                        // Ignorar - apenas acknowledgment do cliente
                    }
                }

                // ==========================================
                // ⚔️ MATCH MANAGER (ID 20014)
                // ==========================================
                if (cmdId === 20014) {
                    const matchData = args.match(/\(([^,)]+)/);
                    if (matchData) {
                        const subCmdMatch = decodeInt(matchData[1]);
                        console.log(`[⚔️ MATCH] SubCmd: ${subCmdMatch}`);
                    }
                }

                // ==========================================
                // 🏰 GUILDA (ID 91000)
                // ==========================================
                if (cmdId === 91000) {
                    console.log(`[🏰 GUILDA] Pedido de guilda recebido`);
                }


                // ==========================================
                // 📊 SISTEMA INFO / REPORT (ID 1501)
                // O cliente reporta specs da máquina
                // ==========================================
                if (cmdId === 1501) {
                    console.log(`[📊 SYSTEM] Info da máquina recebida`);
                    // Não precisa responder - é apenas um report
                }

                // ==========================================
                // 🏠 SISTEMA DE SALAS (ID 20013)
                // ==========================================
                if (cmdId === 20013) {
                    const roomData = parseArrayList(args);
                    const subCmd = roomData[0];
                    const params = roomData[1] || [];

                    console.log(`[🏠 SALA] SubCmd: ${subCmd} | Dados: ${JSON.stringify(params)}`);

                    // 3306: Atualizar Lista de Salas
                    if (subCmd === 3306) {
                        const p20013 = encodeInt(20013);
                        const s3306 = encodeInt(3306);
                        socket.write(`e1:SendMsgToHallClient,(${p20013},(${s3306},(1,1,())))\n`);
                    }

                    // 3301: Criar Sala
                    if (subCmd === 3301) {
                        const roomNameEnc = params[0];
                        const mapId = params[2]; // Já decodificado pelo parseValue
                        const mapType = params[3];
                        const roomUID = 12345;

                        currentRoom = {
                            uid: roomUID,
                            id: 1,
                            name: roomNameEnc,
                            mapId: mapId,
                            mapType: mapType,
                            creator: PLAYER_NAME_ENC
                        };

                        console.log(`[🏠 SALA] Criando sala: (Mapa: ${currentRoom.mapId})`);

                        const p3310 = encodeInt(3310);
                        socket.write(`e1:SendMsgToHallClient,(${p3310},(${encodeInt(roomUID)}))\n`);

                        const p20013 = encodeInt(20013);
                        const s3303 = encodeInt(3303);
                        const s3307 = encodeInt(3307);

                        const roomInfo = `(${encodeInt(1)},'${PLAYER_NAME_ENC}','${roomNameEnc}','',${encodeInt(mapId)},${encodeInt(mapType)},0,10,0,0,0,1,0,0,4,7777,'2024/01/01 12:00:00',${encodeInt(roomUID)},0)`;
                        // Netid (Index 14) deve ser > 0 para ser válido. Captain (Index 17) = 1.
                        const userData = `('${PLAYER_NAME_ENC}',${encodeInt(99)},1,1,0,1,${encodeInt(1015)},1,1,1,1,'Local',0,(),${encodeInt(1)},0,0,1,(),())`;
                        // A lista de usuários deve ter 20 campos (10 nomes e 10 datas)
                        const userList = `('${PLAYER_NAME_ENC}',${userData},'','','','','','','','','','','','','','','','','','')`;

                        setTimeout(() => {
                            // 3303: (Success, (roomInfo, userList, creator))
                            socket.write(`e1:SendMsgToHallClient,(${p20013},(${s3303},(1,(${roomInfo},(${userList}),'${PLAYER_NAME_ENC}'))))\n`);
                            // 3307: (roomInfo, userList)
                            socket.write(`e1:SendMsgToHallClient,(${p20013},(${s3307},(${roomInfo},(${userList}))))\n`);
                        }, 200);
                    }

                    // 3324: Modificar Sala (Troca de Mapa)
                    if (subCmd === 3324) {
                        const changes = params[2];
                        for (let i = 0; i < changes.length; i += 2) {
                            const idx = changes[i];
                            const val = changes[i + 1];
                            if (idx === 4) currentRoom.mapId = val;
                            if (idx === 5) currentRoom.mapType = val;
                        }
                        console.log(`[🏠 SALA] Mapa alterado para: ${currentRoom.mapId}`);
                        const p20013 = encodeInt(20013);
                        const s3324 = encodeInt(3324);
                        const encodedChanges = changes.map(c => typeof c === 'number' ? encodeInt(c) : `'${c}'`).join(',');
                        socket.write(`e1:SendMsgToHallClient,(${p20013},(${s3324},(${encodeInt(currentRoom.uid)},(${encodedChanges}))))\n`);
                    }

                    // 3320: Iniciar Partida (Dentro da Sala)
                    if (subCmd === 3320) {
                        console.log(`[🏠 SALA] Partida iniciada pelo dono! Enviando SelectHero UI...`);
                        const p20013 = encodeInt(20013);
                        const s3320 = encodeInt(3320);
                        socket.write(`e1:SendMsgToHallClient,(${p20013},(${s3320},(0)))\n`);
                    }
                }
            }
        }

        // --- CENA 4: SERVIDOR DE CENA (PlayerUser) ---
        // O cliente conecta aqui depois de receber o pacote 1304
        else if (socketType === "SCENE" && textoRecebido.includes("NGOL")) {
            console.log(`[🌍 CENA] PlayerUser conectou! Criando HeroPlayer...`);
            socket.isEncrypted = true;
            socket.write(`mHeroPlayer:1\n`);
        }
        else if (socketType === "SCENE" && (textoRecebido.includes("CLoadScene") || textoRecebido.includes("NGOL"))) {
            if (textoRecebido.includes("NGOL") && !textoRecebido.includes("PlayerUser")) return;
            const scnId = lastMapId;
            const scnName = lastMapName;
            const mapIdEnc = encodeInt(scnId);
            setTimeout(() => {
                socket.write(`e:CLoadScene,('${scnName}',${mapIdEnc},0)\n`);
                console.log(`[🌍 CENA] CLoadScene enviado: ${scnName} (${scnId})`);
            }, 500);
        }
        else if (socketType === "SCENE" && (textoRecebido.includes("SLoadMapOKMsg") || textoRecebido.includes("loadmapok:True"))) {
            console.log(`[🌍 CENA] Mapa carregado! Enviando dados de spawn do jogador (10001)...`);

            const heroId = 1015;
            const heroIdEnc = encodeInt(heroId);
            const zero = encodeInt(0);
            const one = encodeInt(1);

            // heroinfo (16 campos): Lvl, Exp, State, Time, Chip, Award, Skin, Weapon, Emotion, Pose, ?, UseSkin, UseWeapon, UseEmote, UsePose, Gift
            const heroInfo = `(${one},${zero},${one},'',${zero},(),(),(),(),(),${zero},${heroIdEnc},${one},${one},${one},${zero})`;
            const heroData = `(${heroIdEnc},${heroInfo})`;

            // msg[0]: InitBase (16 campos): Cid, Name, Shili, ModelIndex, Xingtai, WeaponGrp, Sex, Face, Lvl, Exp, IsGM, HeroData, InJidi, ?, UsePaint, ?
            const baseInfo = `(${one},'${PLAYER_NAME_ENC}',${one},${heroIdEnc},${one},${one},${one},${one},${one},${zero},${zero},${heroData},${zero},(),${one},${one})`;

            // msg[1]: InitBattleAttr (100+ campos, mas os 18 primeiros são essenciais)
            const battleAttr = `(${zero},${encodeInt(1000)},${encodeInt(1000)},${zero},${zero},${zero},${zero},${encodeInt(100)},${encodeInt(100)},${encodeInt(10000)},${encodeInt(10000)},${one},${encodeInt(10)},${encodeInt(10)},${encodeInt(10)},${encodeInt(10)},${encodeInt(100)},${encodeInt(10)},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero},${zero})`;

            // msg[2]: InitScn (8 campos): ?, x, z, y, rx, ry, rz, Forward
            const scnInfo = `(${encodeInt(lastMapId)},${encodeInt(1000)},${encodeInt(1000)},${encodeInt(200)},${zero},${zero},${zero},${encodeInt(180)})`;

            // msg_part1: base, battle, scn, buffs, anims, prerogative, special, gene
            const prerogativeSub = `('Local',${one},${one},${one},${one},${zero},'',${one})`;
            const msg_part1 = `(${baseInfo},${battleAttr},${scnInfo},(),(),${prerogativeSub},(),())`;

            // msg2: PlayerState, ?, Bullets, HeroNo, Dazhao, Skills, Super, War
            const bullets = `((),(),())`;
            const msg_part2 = `(${one},${zero},${bullets},${heroIdEnc},(),(),(),())`;

            // Enviar Spawn Packet (10001)
            const p10001_spawn = encodeInt(10001);
            sendPacket(socket, `e1:SendMsgToClient,(${p10001_spawn},(${msg_part1},${msg_part2}))\n`);

            // Sincronizar tempo do servidor de cena (20058)
            const p20058 = encodeInt(20058);
            const now = new Date();
            const serverTime = `${now.getFullYear()}/${now.getMonth() + 1}/${now.getDate()} ${now.getHours()}:${now.getMinutes()}:${now.getSeconds()}`;
            sendPacket(socket, `e1:SendMsgToClient,(${p20058},('${serverTime}',${encodeInt(Math.floor(Date.now() / 1000))}))\n`);
        }

        // --- CENA: Mensagens vindas do PlayerUser (Cena) ---
        else if (socketType === "SCENE" && textoRecebido.includes("SendMsgToServer")) {
            const match = textoRecebido.match(/SendMsgToServer,\(([^,]+),(.*)\)/);
            if (match) {
                const cmdId = decodeInt(match[1]);
                console.log(`[🌍 CENA MSG] ID: ${cmdId}`);
            }
        }
        else if (socketType === "SCENE" && textoRecebido.trim().length > 0) {
            console.log(`[🌍 CENA UNHANDLED] ${textoRecebido.trim()}`);
        }
    });

    socket.on('close', () => {
        console.log(`[🔴 CONEXÃO FECHADA] ${socketType} encerrou.`);
        if (socketType === 'SCENE') inMatch = false;
    });
    socket.on('error', (err) => {
        console.log(`[⚠️ ERRO]:`, err.message);
    });
});

tcpServer.listen(tcpPort, () => {
    console.log(`[🎮 SERVIDOR DO JOGO] Ouvindo TCP na porta ${tcpPort}...`);
});