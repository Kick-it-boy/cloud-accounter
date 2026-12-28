import { afterEach, expect, test, vi } from "vitest";
import { check } from "./health";
afterEach(() => {
  vi.unstubAllGlobals();
});
test.each([
  [200, "ready", true],
  [503, "unavailable", false],
  [200, "running", false],
] as const)("readiness %i %s", async (status, value, result) => {
  vi.stubGlobal("fetch", async () =>
    Response.json({ status: value }, { status }),
  );
  expect(await check("/health/ready", "ready")).toBe(result);
});
