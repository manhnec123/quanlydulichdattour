// Bản đồ các điểm trong tour (mục 4.3).
//   Có khóa trong cauhinh.json: dùng Maps JavaScript API, hiện mọi điểm và đường nối.
//   Không có khóa: nhúng bản đồ của từng điểm, bấm tên để đổi điểm.
import { api } from "./api.js";
import { el } from "./dom.js";

// points: [{ lat, lng, label, title }]
export async function showMap(box, points) {
  box.replaceChildren();
  const frame = el("div", undefined, "map");
  box.append(frame, openLink(points));

  const { google_maps_key: key } = await api("/api/config").catch(() => ({}));
  if (!key) return showEmbed(box, frame, points);
  try {
    await loadGoogle(key, () => showEmbed(box, frame, points));
    drawRoute(frame, points);
  } catch {
    showEmbed(box, frame, points);
  }
}

function showEmbed(box, frame, points) {
  box.querySelector(".map-points")?.remove();
  const iframe = el("iframe");
  iframe.loading = "lazy";
  iframe.referrerPolicy = "no-referrer-when-downgrade";
  frame.replaceChildren(iframe);

  const buttons = points.map((point) => {
    const button = el("button", `${point.label}. ${point.title}`, "small");
    button.type = "button";
    button.addEventListener("click", () => select(point, button));
    return button;
  });
  const list = el("div", undefined, "actions map-points");
  list.append(...buttons);
  if (points.length > 1) frame.before(list);
  select(points[0], buttons[0]);

  function select(point, button) {
    iframe.title = `Bản đồ ${point.title}`;
    iframe.src = `https://maps.google.com/maps?q=${point.lat},${point.lng}&z=13&hl=vi&output=embed`;
    for (const item of buttons) item.setAttribute("aria-pressed", String(item === button));
  }
}

// Mở ứng dụng hoặc trang Google Maps, không cần khóa
function openLink(points) {
  const at = ({ lat, lng }) => `${lat},${lng}`;
  const link = el("a", points.length > 1 ? "Mở cả hành trình trong Google Maps" : "Mở trong Google Maps");
  if (points.length > 1) {
    const query = new URLSearchParams({ api: 1, origin: at(points[0]), destination: at(points.at(-1)) });
    const middle = points.slice(1, -1).slice(0, 9); // Google Maps nhận tối đa 9 điểm giữa
    if (middle.length > 0) query.set("waypoints", middle.map(at).join("|"));
    link.href = `https://www.google.com/maps/dir/?${query}`;
  } else {
    link.href = `https://www.google.com/maps/search/?${new URLSearchParams({ api: 1, query: at(points[0]) })}`;
  }
  link.target = "_blank";
  link.rel = "noopener";
  const line = el("p");
  line.append(link);
  return line;
}

function loadGoogle(key, onRejected) {
  return new Promise((resolve, reject) => {
    window.gm_authFailure = onRejected; // Google gọi hàm này khi khóa sai hoặc chưa bật thanh toán
    window.onGoogleMapsReady = resolve;
    const script = el("script");
    script.src = `https://maps.googleapis.com/maps/api/js?${new URLSearchParams({ key, language: "vi", loading: "async", callback: "onGoogleMapsReady" })}`;
    script.onerror = reject;
    document.head.append(script);
  });
}

function drawRoute(frame, points) {
  const maps = window.google.maps;
  const map = new maps.Map(frame, { center: points[0], zoom: 12 });
  const info = new maps.InfoWindow();
  const bounds = new maps.LatLngBounds();
  for (const point of points) {
    const position = { lat: point.lat, lng: point.lng };
    const marker = new maps.Marker({ map, position, label: String(point.label), title: point.title });
    marker.addListener("click", () => {
      info.setContent(el("strong", `${point.label}. ${point.title}`));
      info.open({ map, anchor: marker });
    });
    bounds.extend(position);
  }
  if (points.length > 1) {
    new maps.Polyline({ map, path: points, strokeColor: "#1d4ed8", strokeWeight: 3 });
    map.fitBounds(bounds);
  }
}
