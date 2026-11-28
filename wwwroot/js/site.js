async function postJson(url, body) {
  const res = await fetch(url, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(body ?? {})
  });
  return await res.json();
}

function formatBaht(n) {
  return Number(n || 0).toLocaleString("th-TH", { maximumFractionDigits: 2 }) + " บาท";
}

function refreshIcons() {
  if (window.lucide) window.lucide.createIcons();
}

document.addEventListener("DOMContentLoaded", refreshIcons);
document.addEventListener("alpine:initialized", () => queueMicrotask(refreshIcons));
