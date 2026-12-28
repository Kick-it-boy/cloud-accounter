export async function check(path: string, expected: string) {
  try {
    const response = await fetch(path, {
      signal: AbortSignal.timeout(5000),
      cache: "no-store",
    });
    return response.ok && (await response.json()).status === expected;
  } catch {
    return false;
  }
}
