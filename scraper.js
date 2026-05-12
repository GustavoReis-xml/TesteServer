const axios = require('axios');
const fs = require('fs');
const path = require('path');

// A URL base onde os arquivos parecem estar hospedados
const BASE_URL = 'http://trig.2cdn.xyz/TRIG/res1/res/1.1.1/StreamingAssets/';

// A lista extraída do seu XML
const fileList = [
    'baxi/iteminfo.xml',
    'baxi/bgloading.xml',
    'baxi/playerskill.xml',
    'baxi/materialTag.xml',
    'baxi/weapon.xml',
    'baxi/heroinfo.xml',
    'baxi/Npc.xml',
    'baxi/Npc_AI.xml',
    'baxi/Gem.xml',
    'baxi/Chariot.xml',
    'baxi/Elevator.xml',
    'baxi/Graphic_Card_Ladder.xml',
    'baxi/LanZuanReward.xml',
    'baxi/mapeffect.xml',
    'baxi/fbset.xml',
    'baxi/fbmodel.xml',
    'baxi/hint.xml',
    'baxi/dazhao.xml',
    'baxi/buff.xml',
    'baxi/preload.xml',
    'baxi/Hudong.xml',
    'baxi/herounlock.xml',
    'baxi/heroaward.xml',
    'baxi/playerface.xml',
    'baxi/shopdata.xml',
    'baxi/heroskillinfo.xml',
    'baxi/herounlockbg.xml',
    'baxi/task.xml',
    'baxi/loadtipstxt.xml',
    'baxi/NewPlayerLearn.xml',
    'baxi/wenjuan.xml',
    'baxi/libaoreward.xml',
    'baxi/MatchModel.xml',
    'baxi/HuangZuanReward.xml',
    'baxi/act_skyladder.xml',
    'baxi/robot.xml',
    'baxi/robot_ai.xml',
    'baxi/actdatingaward.xml',
    'baxi/playerpaint.xml',
    'baxi/SignReward.xml',
    'baxi/pvedata.xml',
    'baxi/monsterunlock.xml',
    'baxi/qianghuadata.xml',
    'baxi/sevenday.xml',
    'baxi/act_weeklogin.xml',
    'baxi/act_skyeveryday.xml',
    'baxi/act_newsoldier.xml',
    'baxi/act_weekendonline.xml',
    'baxi/act_kaixuegift.xml',
    'baxi/act_matchreward.xml',
    'baxi/act_goddessgift.xml',
    'baxi/act_weekcharge.xml',
    'baxi/dtsmap.xml',
    'baxi/act_luckydraw.xml',
    'baxi/act_bogoact.xml',
    'baxi/heroskill.xml',
    'baxi/act_herodiscount.xml',
    'baxi/act_rechargezuan.xml',
    'baxi/act_rechargeitem.xml',
    'baxi/NaLianXureward.xml',
    'baxi/act_namatchreward.xml',
    'baxi/act_discountitem.xml',
    'baxi/act_herolimitbuy.xml',
    'baxi/act_huiliuact.xml',
    'baxi/taskchapter.xml',
    'baxi/act_heroreturn.xml',
    'baxi/act_discountshop.xml',
    'baxi/genedata.xml',
    'baxi/act_tuijian.xml',
    'baxi/fbopenset.xml',
    'baxi/act_wishtree.xml',
    'baxi/act_pvpeveryweek.xml',
    'baxi/act_openhero.xml',
    'baxi/exchangecenter.xml',
    'baxi/act_multibogo.xml',
    'baxi/act_winteract.xml',
    'baxi/heroparts.xml',
    'baxi/act_jierilogin.xml',
    'baxi/guildfuli.xml',
    // Adicionando alguns dos arquivos comentados só para testar a sorte!
    'UI/MainUI.assetbundle',
    'ani/FPS_Weapon_Animator_Controller.assetbundle',
    'UI/common_shader.unity3d'
];

async function downloadFile(filePath) {
    const url = BASE_URL + filePath;
    const localPath = path.join(__dirname, 'downloads', filePath);

    // Cria as pastas necessárias (ex: a pasta 'baxi' ou 'UI')
    fs.mkdirSync(path.dirname(localPath), { recursive: true });

    try {
        console.log(`Baixando: ${url}...`);
        const response = await axios({
            method: 'get',
            url: url,
            responseType: 'stream'
        });

        // Salva o arquivo no disco
        response.data.pipe(fs.createWriteStream(localPath));
        
        return new Promise((resolve, reject) => {
            response.data.on('end', () => {
                console.log(`[SUCESSO] Salvo em: ${localPath}`);
                resolve();
            });
            response.data.on('error', err => reject(err));
        });

    } catch (error) {
        if (error.response && error.response.status === 404) {
            console.log(`[ERRO 404] Arquivo não encontrado: ${filePath}`);
        } else {
            console.error(`[ERRO] Falha ao baixar ${filePath}: ${error.message}`);
        }
    }
}

async function startScraping() {
    console.log("Iniciando a extração do CDN do Triggerun...");
    for (const file of fileList) {
        await downloadFile(file);
        // Pequena pausa para não derrubar o servidor e ser bloqueado
        await new Promise(resolve => setTimeout(resolve, 500)); 
    }
    console.log("Extração concluída!");
}

startScraping();