// Tọa độ dạng "16.0544, 108.2022", đúng như khi bấm chuột phải trên Google Maps rồi sao chép.

export function parseCoordinates(text) {
  const match = text.trim().match(/^\(?\s*(-?\d+(?:\.\d+)?)\s*[,; ]\s*(-?\d+(?:\.\d+)?)\s*\)?$/);
  return match ? { latitude: Number(match[1]), longitude: Number(match[2]) } : null;
}

export const formatCoordinates = ({ latitude, longitude }) => (latitude == null ? "" : `${latitude}, ${longitude}`);
