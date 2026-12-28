import { useEffect, useState } from "react";
import { check } from "./api/health";
function Services() {
  const [state, setState] = useState<boolean[]>([]);
  useEffect(() => {
    let active = true;
    Promise.all([
      check("/health", "running"),
      check("/health/ready", "ready"),
    ]).then((results) => {
      if (active) setState(results);
    });
    return () => {
      active = false;
    };
  }, []);
  return (
    <section aria-live="polite">
      {["React frontend", "ASP.NET Core API", "PostgreSQL"].map((name, i) => {
        const ok = i === 0 ? true : state[i - 1];
        return (
          <div key={name}>
            <span>{name}</span>
            <strong className={ok === undefined ? "" : ok ? "ok" : "error"}>
              {ok === undefined
                ? "Checking…"
                : ok
                  ? "Connected"
                  : i === 2 && !state[0]
                    ? "Unknown"
                    : "Unavailable"}
            </strong>
          </div>
        );
      })}
    </section>
  );
}
export default function App() {
  const [version, refresh] = useState(0);
  return (
    <main>
      <header>
        <b>IO</b>InvoiceOps<small>LOCAL</small>
      </header>
      <article>
        <small>DEVELOPMENT</small>
        <h1>Service status</h1>
        <Services key={version} />
        <button onClick={() => refresh(version + 1)}>Check again ↻</button>
      </article>
    </main>
  );
}
