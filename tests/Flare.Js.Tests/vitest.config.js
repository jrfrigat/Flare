import { defineConfig } from 'vitest/config';
import { fileURLToPath } from 'node:url';
import { resolve } from 'node:path';

const sharedJs = fileURLToPath(new URL('../../src/Flare.Components/wwwroot/js', import.meta.url));

// Satellite packages import shared scripts by their published URL layout
// ('../../Flare.Components/js/...' under _content), which has no matching path in the source tree.
const sharedPackageJs = {
  name: 'flare-shared-package-js',
  resolveId(source, importer) {
    const match = /^\.\.\/\.\.\/Flare\.Components\/js\/([^/]+\.js)$/.exec(source);
    if (match && importer) return resolve(sharedJs, match[1]);
    return null;
  },
};

export default defineConfig({
  plugins: [sharedPackageJs],
  test: {
    // jsdom gives the DOM the modules are written against: DOMParser, importNode, replaceChildren.
    // What it does NOT give is Element.setHTML, and that is stated rather than worked around - see the
    // note at the top of sanitize.test.js about which path this suite therefore covers.
    environment: 'jsdom',
    include: ['**/*.test.js'],
    // The modules under test live in the packages, not beside the tests.
    root: '.',
  },
});
