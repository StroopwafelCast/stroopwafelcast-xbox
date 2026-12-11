// Draws the app's pictures from the logo: the tiles, the splash and the address page's logo
// (StroopwafelCast.Xbox/Assets), and the Store listing's art (Store/, uploaded by hand in Partner Center).
// Run: cd Art && npm ci && npm run render  (headless Chromium from Playwright; font: Ubuntu).
// mark.svg is a copy of the server repo's web/src/assets/stroopwafelcast-mark.svg, which its scripts/render-logo.mjs
// draws: when the logo changes, copy it again and run this.
import { readFileSync } from "node:fs"
import { chromium } from "playwright"

const here = (path) => new URL(path, import.meta.url).pathname
const source = readFileSync(here("mark.svg"), "utf8")
const mark = source.match(/<g transform="scale\(1\)">([\s\S]*)<\/g><\/svg>/)[1]

const markSvg = (size, { background, scale = 1, radius = 0 } = {}) =>
  `<svg xmlns="http://www.w3.org/2000/svg" width="${size}" height="${size}" viewBox="-50 -50 100 100">` +
  (background ? `<rect x="-50" y="-50" width="100" height="100" rx="${radius}" fill="${background}"/>` : "") +
  `<g transform="scale(${scale})">${mark}</g></svg>`

const browser = await chromium.launch()
const page = await browser.newPage({ viewport: { width: 1280, height: 720 } })
async function png(file, html, selector) {
  await page.setContent(`<style>html,body{margin:0;background:transparent}svg{display:block}</style>${html}`)
  await page.evaluate(() => document.fonts.ready)
  await page.locator(selector).screenshot({ path: here(`../${file}`), omitBackground: true })
}
const dark = "#1c120a"

// The mark beside the wordmark, `height` high.
const lockup = (height) =>
  `<div style="display:flex;align-items:center;gap:${height * 0.12}px">${markSvg(height)}` +
  `<div style="white-space:nowrap;font:700 ${height * 0.46}px/1 Ubuntu,sans-serif;letter-spacing:${-height * 0.009}px;` +
  `color:#dc9230">Stroopwafel<span style="color:#bd6c17">Cast</span></div></div>`
const box = (width, height, inner, background = "transparent") =>
  `<div id="b" style="width:${width}px;height:${height}px;display:flex;align-items:center;justify-content:center;` +
  `background:${background}">${inner}</div>`

// Tiles and splash at 100 % and 200 %, and the address page's logo.
const assets = "StroopwafelCast.Xbox/Assets"
for (const [scale, s] of [["scale-100", 1], ["scale-200", 2]]) {
  await png(`${assets}/Square44x44Logo.${scale}.png`, markSvg(44 * s, { scale: 0.96 }), "svg")
  await png(`${assets}/StoreLogo.${scale}.png`, markSvg(50 * s, { background: dark, scale: 0.82 }), "svg")
  await png(`${assets}/Square150x150Logo.${scale}.png`, markSvg(150 * s, { background: dark, scale: 0.6 }), "svg")
  await png(`${assets}/Wide310x150Logo.${scale}.png`, box(310 * s, 150 * s, lockup(44 * s), dark), "#b")
  await png(`${assets}/SplashScreen.${scale}.png`, box(620 * s, 300 * s, lockup(96 * s)), "#b")
}
await png(`${assets}/Lockup.png`, `<div id="b" style="display:inline-block;padding:0 4px">${lockup(192)}</div>`, "#b")

// The Store listing (the sizes Partner Center asks of an app on Xbox). The mark on a dark glow with the waffle's lattice
// and its broadcast arcs spreading out. Titled images keep the title in the top two-thirds (the Store lays text over the
// bottom third); the super hero art and the promotional square have no text, as asked.
const tagline = "Films, series, music, live TV and radio, from your own server"
const title = (top, px) =>
  `<div style="position:absolute;left:0;right:0;top:${top}px;text-align:center;white-space:nowrap;` +
  `font:700 ${px}px/1.2 Ubuntu,sans-serif;letter-spacing:${-px * 0.019}px;color:#dc9230">` +
  `Stroopwafel<span style="color:#bd6c17">Cast</span></div>`
const line = (top, px, width, text) =>
  `<div style="position:absolute;left:50%;top:${top}px;width:${width}px;margin-left:${-width / 2}px;text-align:center;` +
  `font:500 ${px}px/1.3 Ubuntu,sans-serif;color:#f0d9b5">${text}</div>`
// The mark `size` wide, centred at x, y, with what goes on top of the scene.
function scene(width, height, { x, y, size }, over = "") {
  const k = size / 100
  const [cx, cy] = [x - 6 * k, y + 6 * k] // the disc's centre
  const arc = (r, opacity) => {
    const [from, to] = [(-74 * Math.PI) / 180, (-16 * Math.PI) / 180]
    const R = r * k
    return `<path stroke-opacity="${opacity}" d="M${cx + R * Math.cos(from)} ${cy + R * Math.sin(from)} ` +
      `A${R} ${R} 0 0 1 ${cx + R * Math.cos(to)} ${cy + R * Math.sin(to)}"/>`
  }
  const step = 12 * k
  const far = Math.hypot(width, height)
  return `<div id="b" style="position:relative;overflow:hidden;width:${width}px;height:${height}px;` +
    `background:radial-gradient(circle at ${cx}px ${cy}px,#45270e 0,#25170b ${size * 0.95}px,#130b05 ${far * 0.7}px)">` +
    `<svg width="${width}" height="${height}" style="position:absolute;inset:0;` +
    `mask-image:radial-gradient(circle at ${cx}px ${cy}px,#000 ${size * 0.45}px,transparent ${size * 1.7}px)">` +
    `<defs><pattern id="l" width="${step}" height="${step}" patternUnits="userSpaceOnUse" ` +
    `patternTransform="rotate(45 ${cx} ${cy}) translate(${cx} ${cy})">` +
    `<path d="M0 0V${step}M0 0H${step}" stroke="#d98c2b" stroke-opacity="0.08" stroke-width="${1.6 * k}"/></pattern></defs>` +
    `<rect width="100%" height="100%" fill="url(#l)"/></svg>` +
    `<svg width="${width}" height="${height}" style="position:absolute;inset:0">` +
    `<g fill="none" stroke="#d98c2b" stroke-width="${4.5 * k}" stroke-linecap="round">` +
    `${arc(66, 0.5)}${arc(78, 0.32)}${arc(91, 0.2)}${arc(105, 0.11)}</g></svg>` +
    `<div style="position:absolute;left:${x - size / 2}px;top:${y - size / 2}px">${markSvg(size)}</div>${over}</div>`
}
async function art(file, width, height, html) {
  await page.setViewportSize({ width, height })
  await png(`Store/${file}`, html, "#b")
}
// Store logos: 2:3 poster art and 1:1 box art (both required on Xbox, with the title), the 1:1 app tile.
await art("PosterArt-1440x2160.png", 1440, 2160,
  scene(1440, 2160, { x: 720, y: 600, size: 720 }, title(1010, 150) + line(1240, 58, 1100, tagline)))
await art("BoxArt-2160x2160.png", 2160, 2160, scene(2160, 2160, { x: 1080, y: 690, size: 820 }, title(1150, 210)))
await art("AppTile-300x300.png", 300, 300, `<div id="b">${markSvg(300, { background: dark, scale: 0.82 })}</div>`)
// Display art: 16:9 super hero art (no text), and Xbox's titled hero art, branded key art and promotional square.
await art("SuperHeroArt-3840x2160.png", 3840, 2160, scene(3840, 2160, { x: 2620, y: 840, size: 1240 }))
await art("TitledHeroArt-1920x1080.png", 1920, 1080, scene(1920, 1080, { x: 960, y: 290, size: 400 }, title(530, 120)))
await art("BrandedKeyArt-584x800.png", 584, 800, scene(584, 800, { x: 292, y: 225, size: 290 }, title(395, 58)))
await art("PromotionalSquareArt-1080x1080.png", 1080, 1080, scene(1080, 1080, { x: 540, y: 540, size: 600 }))

await browser.close()
