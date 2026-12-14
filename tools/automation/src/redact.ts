const SECRET = /(api[_-]?key|authorization|bearer|password|secret|token|cookie)\s*[:=]\s*\S+/gi;

export function redact(text: string): string {
  return text.replace(SECRET, "$1=[redacted]");
}
