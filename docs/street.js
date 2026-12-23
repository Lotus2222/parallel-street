'use strict';

const worlds = [
  ['午后', 'Afternoon', '晒透的白墙，树荫刚好挪到车座上。'],
  ['粗野派', 'Brutalism', '顺着红扶手，能看见两栋楼之间的天桥。'],
  ['苏维埃波', 'Sovietwave', '天还没黑，广播塔下已经亮了几扇窗。'],
  ['赛博朋克', 'Cyberpunk', '雨下了一夜，冰室的招牌还亮着。'],
  ['墨西哥现代主义', 'Mexican modernism', '蓝花楹翻过院墙，落在另一种颜色里。'],
  ['蒸汽朋克', 'Steampunk', '钟表铺的橱窗里，每一块表都走得不一样。'],
  ['复古未来主义', 'Retrofuturism', '从这里寄一封信，邮戳上会是哪一年？'],
  ['Neo-Aero 新古早', 'Neo-Aero', '屏幕那头的草坡，原来就在街的尽头。'],
  ['砼核', 'Concretecore', '雪把楼间的风声压得很低。'],
  ['巴洛克主义', 'Baroque', '巷口的铜马，听得见远处喷泉的水声。'],
  ['装饰艺术', 'Art Deco', '最后一场电影散了，门厅里还在弹琴。'],
  ['包豪斯', 'Bauhaus', '从街对面看，楼梯在玻璃后面拐了个弯。'],
  ['怀旧核', 'Nostalgiacore', '汽水瓶排在窗台上，等放学的铃声。'],
  ['梦核', 'Dreamcore', '泳池的水放干了，回声还留在瓷砖里。'],
  ['代谢派', 'Metabolism', '电车进站的时候，圆窗里又多亮了一盏灯。'],
  ['太阳朋克', 'Solarpunk', '水渠穿过菜园，风从屋顶的叶子间吹下来。'],
  ['哥布林核', 'Goblincore', '雨停了很久，蘑菇伞下还在滴水。'],
  ['法国新浪潮', 'Nouvelle Vague', '一九六〇年六月十六日，咖啡馆的收音机开着。'],
  ['深井城', 'The Pump District', '往下看，最后一盏灯还远没到井底。']
];
const $ = id => document.getElementById(id);
const num = i => String(i + 1).padStart(2, '0');
const clamp = (n, low, high) => Math.max(low, Math.min(n, high));
const stops = [...document.querySelectorAll('[data-stop]')];
const stage = $('stage'), camera = $('camera'), atlas = $('atlas');
let world = -1, stop = -1, generation = 0, loadTimer, noteTimer;
let yaw = 1.34, pitch = 5, zoom = 1, focal = 600, redraw = 0;
let drag, hideHud = false;

// Each image is a 90° rectilinear camera view, with the same optical center.
// Pull the cube origin forward to coincide with the CSS perspective point.
const faces = {f:'rotateY(0deg)', r:'rotateY(-90deg)', b:'rotateY(180deg)',
               l:'rotateY(90deg)', u:'rotateX(-90deg)', d:'rotateX(90deg)'};
function frame() {
  redraw = 0;
  const w = stage.clientWidth, h = stage.clientHeight;
  focal = Math.round(Math.max(h * (w < h * .75 ? .735 : .87), w * .445) * zoom);
  $('lens').style.perspective = focal + 'px';
  camera.style.transform = 'translateZ(' + focal + 'px) rotateX(' + pitch + 'deg) rotateY(' + yaw + 'deg)';
}
function draw() { if (!redraw) redraw = requestAnimationFrame(frame); }
window.addEventListener('resize', draw);
function center() {
  yaw = stop === 0 ? (world === 2 && innerWidth < innerHeight * .75 ? -6 : 1.34) : 0;
  pitch = [5, 2, 0][stop];
  zoom = 1;
  draw();
}
function note(text, delay=2600) {
  clearTimeout(noteTimer);
  $('status').hidden = !text;
  $('status').textContent = text;
  if (text && delay) noteTimer = setTimeout(() => note(''), delay);
}
function switchView() {
  const id = ++generation, key = num(world) + '-' + stop;
  clearTimeout(loadTimer);
  stage.setAttribute('aria-busy','true');
  stage.setAttribute('aria-label',worlds[world][0] + ' · ' + stops[stop].textContent + '全景');
  note('');
  const timer = setTimeout(() => {
    if (id === generation && stage.getAttribute('aria-busy') === 'true') note('正在进入街道…', 0);
  }, 500);
  loadTimer = setTimeout(async () => {
    try {
      const images = await Promise.all(Object.entries(faces).map(async ([face, rotation]) => {
        const image = new Image();
        image.alt = '';
        image.draggable = false;
        image.style.transform = rotation + ' translateZ(-768px)';
        image.src = 'pano/' + key + '-' + face + '.webp';
        await image.decode();
        return image;
      }));
      if (id !== generation) return;
      camera.replaceChildren(...images);
      camera.dataset.view = key;
      $('poster').hidden = true;
      note('');
      frame();
    } catch {
      if (id !== generation) return;
      camera.replaceChildren();
      $('poster').src = stop ? 'pano/' + key + '-f.webp' : 'images/' + num(world) + '-lane.webp';
      $('poster').hidden = false;
      note('暂时无法加载全景，显示实机静帧');
    } finally {
      clearTimeout(timer);
      if (id === generation) stage.setAttribute('aria-busy', 'false');
    }
  }, camera.childElementCount ? 55 : 0);
}
function change(next, position=stop, push=true) {
  const previous = world, first = world < 0;
  world = (next + worlds.length) % worlds.length;
  position = clamp(position, 0, 2);
  const moved = stop !== position;
  stop = position;
  if (first || moved) center();
  if (previous === world && !moved && camera.childElementCount) return;
  const [name, english, caption] = worlds[world];
  $('ordinal').textContent = num(world);
  $('english').textContent = english;
  $('world').textContent = name;
  $('caption').textContent = caption;
  document.title = name + ' · 平行街道';
  if (first) $('poster').src = 'images/' + num(world) + '-lane.webp';
  stops.forEach((b,i) => b.setAttribute('aria-pressed',i === stop));
  for (const bar of [$('strip'),$('grid-worlds')]) {
    [...bar.children].forEach((b,i) => b.setAttribute('aria-current',i === world));
  }
  const strip = $('strip'), active = strip.children[world];
  const offset = active.offsetLeft - (strip.clientWidth - active.offsetWidth) / 2;
  strip.scrollLeft = offset < 20 ? 0 : offset;
  if (push) history.replaceState(null, '', '#' + num(world) + '/' + (stop + 1));
  if (previous !== world && listening) play();
  switchView();
}
function fromHash() {
  const found = /^#(\d{1,2})(?:\/([1-3]))?$/.exec(location.hash);
  const valid = found && +found[1] >= 1 && +found[1] <= worlds.length;
  change(valid ? +found[1]-1 : 2, valid ? +(found[2] || 1)-1 : 0, false);
}
window.addEventListener('hashchange', fromHash);

for (const [i, [title]] of worlds.entries()) {
  for (const inGrid of [false,true]) {
    const button = document.createElement('button');
    button.className = 'tile';
    button.title = title;
    button.setAttribute('aria-label',num(i) + ' ' + title);
    button.innerHTML = '<img alt="" src="thumbs/' + num(i) + '.webp"><span>' + num(i) + '</span>' +
      (inGrid ? '<strong>' + title + '</strong>' : '');
    button.onclick = () => {
      if (atlas.open) atlas.close();
      change(i);
    };
    $(inGrid ? 'grid-worlds' : 'strip').appendChild(button);
  }
}
$('browse').onclick = () => {
  atlas.showModal();
  $('grid-worlds').children[world].scrollIntoView({block:'nearest'});
};
$('close-atlas').onclick = () => atlas.close();
atlas.onclick = e => {
  const b = atlas.getBoundingClientRect();
  if (e.clientX < b.left || e.clientX > b.right || e.clientY < b.top || e.clientY > b.bottom) atlas.close();
};
$('prev-world').onclick = () => change(world-1);
$('next-world').onclick = () => change(world+1);
stops.forEach((b,i) => b.onclick = () => i === stop ? center() : change(world,i));

function toggleHud() {
  hideHud = !hideHud;
  document.body.classList.toggle('clear',hideHud);
  $('restore').hidden = !hideHud;
  document.querySelectorAll('.hud').forEach(el => el.inert = hideHud);
}
$('hide').onclick = $('restore').onclick = toggleHud;
$('full').hidden = !document.fullscreenEnabled;
$('full').onclick = async () => {
  try {
    if (document.fullscreenElement) await document.exitFullscreen();
    else await document.documentElement.requestFullscreen();
  } catch { note('当前浏览器不支持全屏'); }
};
document.addEventListener('fullscreenchange', () => {
  const full = !!document.fullscreenElement;
  $('full').setAttribute('aria-label',full ? '退出全屏' : '全屏');
  $('full').querySelector('use').setAttribute('href', full ? '#shrink' : '#expand');
  draw();
});

stage.addEventListener('pointerdown', e => {
  if (!e.isPrimary || e.button !== 0) return;
  stage.setPointerCapture(e.pointerId);
  drag = {x:e.clientX, y:e.clientY, yaw, pitch, moved:false};
});
stage.addEventListener('pointermove', e => {
  if (!drag || !e.isPrimary) return;
  const x = drag.x - e.clientX, y = e.clientY - drag.y;
  if (!drag.moved && x*x + y*y < 16) return;
  drag.moved = true;
  const sensitivity = 58 / focal * (e.pointerType === 'touch' ? 1.65 : 1.08);
  yaw = drag.yaw + x*sensitivity;
  pitch = clamp(drag.pitch + y*sensitivity, -89.9, 89.9);
  $('hint').style.opacity = '0';
  draw();
});
stage.addEventListener('pointerup', e => {
  if (!e.isPrimary) return;
  if (drag && !drag.moved) toggleHud();
  drag = null;
});
stage.addEventListener('lostpointercapture', e => { if (e.isPrimary) drag = null; });
stage.addEventListener('wheel', e => {
  if (e.ctrlKey) return;
  e.preventDefault();
  zoom = clamp(zoom*Math.exp(-e.deltaY*.001),.77,2.2);
  draw();
}, {passive:false});

// Two beds cross-fade on request. Never start audio on page load or leave it playing in a hidden tab.
const beds = [new Audio(), new Audio()];
let listening = false, track = 0, fade = 0, audioId = 0;
function labelSound() {
  $('sound').setAttribute('aria-pressed',listening);
  $('sound').setAttribute('aria-label',listening ? '关闭环境声' : '播放环境声');
}
function quiet() {
  audioId++;
  cancelAnimationFrame(fade);
  for (const b of beds) b.pause();
}
async function play() {
  const id = ++audioId;
  cancelAnimationFrame(fade);
  const old = beds[track], current = beds[track = 1 - track], level = old.volume;
  current.pause();
  current.loop = true;
  current.volume = 0;
  current.src = 'sounds/' + num(world) + '.mp3';
  try {
    await current.play();
    if (audioId !== id) return;
    const started = performance.now();
    function mix(time) {
      const ratio = clamp((time - started) / 550,0,1);
      current.volume = .56 * ratio;
      old.volume = level * (1 - ratio);
      if (ratio < 1) fade = requestAnimationFrame(mix);
      else old.pause();
    }
    fade = requestAnimationFrame(mix);
  } catch {
    if (id !== audioId) return;
    quiet();
    listening = false;
    labelSound();
    note('环境声加载失败，请重新开启');
  }
}
$('sound').onclick = () => {
  listening = !listening;
  labelSound();
  if (listening) play(); else quiet();
};
document.addEventListener('visibilitychange', () => {
  if (document.hidden) quiet();
  else if (listening) play();
});

document.addEventListener('keydown', e => {
  if (atlas.open || e.ctrlKey || e.metaKey || e.altKey) return;
  switch (e.key.toLowerCase()) {
    case 'arrowleft': change(world-1); break;
    case 'arrowright': change(world+1); break;
    case 'arrowup': case 'w': change(world,stop+1); break;
    case 'arrowdown': case 's': change(world,stop-1); break;
    case 'm': if (!e.repeat) $('sound').click(); break;
    case 'f': if (!e.repeat && !$('full').hidden) $('full').click(); break;
    case 'r': center(); break;
    case 'escape': if (hideHud) toggleHud(); else center(); break;
    case ' ':
      if (e.target.matches('a,button') && e.target.matches(':focus-visible')) return;
      if (!e.repeat) toggleHud();
      break;
    default: return;
  }
  e.preventDefault();
});
fromHash();
