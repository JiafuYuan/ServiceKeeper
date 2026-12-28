import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const webRoot = path.resolve(__dirname, "..");
const distDir = path.join(webRoot, "dist");
const wwwrootDir = path.resolve(
  webRoot,
  "..",
  "..",
  "server",
  "YiAbpServer",
  "Yi.Abp.Net8",
  "src",
  "Yi.Abp.Web",
  "wwwroot"
);

if (!fs.existsSync(path.join(distDir, "index.html"))) {
  console.error(`[sync-wwwroot] 未找到构建产物：${path.join(distDir, "index.html")}，请先执行 pnpm build`);
  process.exit(1);
}

fs.mkdirSync(wwwrootDir, { recursive: true });

// 清理旧前端静态构建文件，保留后端运行期文件目录 server/
const preservedTopLevel = new Set(["server"]);
for (const entry of fs.readdirSync(wwwrootDir)) {
  if (preservedTopLevel.has(entry)) {
    continue;
  }
  fs.rmSync(path.join(wwwrootDir, entry), { recursive: true, force: true });
}

fs.cpSync(distDir, wwwrootDir, { recursive: true, force: true });
console.log(`[sync-wwwroot] 已同步前端构建产物：${distDir} -> ${wwwrootDir}`);
