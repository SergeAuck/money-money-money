# Copilot Instructions for money-ui

This is a minimal React + TypeScript front‑end built with **Vite**.  It currently serves the purpose of a small UI prototype and the only real component is `src/App.tsx`.

These notes are written for AI-assisted coding agents to get productive immediately.

---

## Big picture architecture

* **Entry point:** `src/main.tsx` renders a `<StrictMode>` wrapping `App`.
* **Core UI:** `src/App.tsx` (plus `src/assets` for logos) holds the only visible code today.
* **Build system:** Vite handles development server, HMR, and production bundling.  `vite.config.ts` is almost stock with the React plugin enabled.
* **TypeScript:** two referenced configs (app + node) are used.  `tsconfig.app.json` covers the browser code (`include: ["src"]`); `tsconfig.node.json` is used by tooling (`vite.config.ts`).
* **Styling:** global CSS in `src/index.css` and component CSS in `src/App.css`.  Assets imported via ES modules (`import reactLogo from "./assets/react.svg"`).

There are no back‑end services, tests, or state management libraries yet – this repo is a starting point.  If features are added, keep them under `src/` with one directory per component or feature.

## Developer workflows & commands

```bash
# install dependencies (npm / yarn / pnpm is fine - package.json is standard)
npm install

# start development server with HMR
npm run dev

# run TypeScript build checks and produce a production bundle
npm run build      # runs `tsc -b && vite build`

# preview the production build
npm run preview

# lint all source files
npm run lint
```

There are no automated tests configured; add your own (Jest/Vitest) under `src/` if needed.  Any new build steps should be added to `package.json` scripts and documented here.

> **Note:** `npm run build` deliberately runs `tsc -b` before `vite build` so that type errors in non‑bundled files are reported.  Maintain this order when adding new references.

## Project conventions & patterns

* **Strict TypeScript rules.**  Both tsconfigs enable `strict`, `noUnusedLocals`, `noUnusedParameters`, and other lint‑friendly options.  New code should not disable these unless absolutely necessary.
* **Imports.**  Use relative paths within `src`.  Vite’s `moduleResolution: "bundler"` and `allowImportingTsExtensions` mean you can import `.ts`/`.tsx` files directly, but there are no custom path aliases defined yet.
* **CSS and assets.**  Import CSS from components (`import "./App.css"`) and assets via ES imports (`import logo from "./assets/logo.svg"`).  Vite will handle bundling.
* **React version.**  Uses React 19 with the `react-jsx` JSX transform.  Components are function components with hooks.
* **ESLint.**  Basic configuration in `eslint.config.js` from the template.  When expanding rules, prefer adding configs as shown in the README.

## Integration points & dependencies

* **External libs:** only `react` and `react-dom` at runtime; various devDependencies support TypeScript, ESLint, and Vite.
* **Environmental variables:** Vite supports `import.meta.env`.  There are no env‑specific files yet; add `.env`/`.env.local` as needed.
* **Public folder:** static files placed in `public/` are served at root.  Use for favicon or other assets that don’t need processing.

## When extending the project

1. Add new components under `src/components` or `src/featureX`.
2. Update `tsconfig.app.json` if you add non‑`src` code that needs type checking.
3. Update `package.json` scripts for new tasks (tests, storybook, etc.) and document them here.
4. Keep the Vite config minimal; any plugin additions should be justified in comments.
5. Keep README in sync with high‑level changes.

## Tips for AI agents

* Look at `src/App.tsx` to understand existing coding style; new components should follow similar patterns.
* The project is small: search for `vite` or `react` to find relevant config locations.  There are no hidden service directories.
* When writing or modifying code, run `npm run lint` and `npm run build` locally to catch errors early; the latter will fail on type problems.
* If asked to scaffold tests or utilities, mention which files to create (e.g. `src/__tests__/...`) even though none exist currently.

---

Ask the user if any part of the setup is missing or if they need more specific guidelines.