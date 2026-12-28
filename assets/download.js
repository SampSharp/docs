// Fills in the download buttons on the download page with the newest releases from GitHub.
// Without JavaScript, or when GitHub can't be reached, the page keeps its links to the releases pages.
(() => {
  const sources = {
    openmp: {
      repository: "SampSharp/openmultiplayer-x64-builds",
      // Newest stable release.
      select: (releases) => newest(releases.filter((r) => !r.prerelease)),
      windows: (release) => asset(release, (name) => /^open\.mp-win-x64-.+\.zip$/.test(name)),
      linux: (release) => asset(release, (name) => /^open\.mp-linux-x86_64-dynssl-.+\.tar\.xz$/.test(name)),
    },
    sampsharp: {
      repository: "ikkentim/SampSharp",
      // Newest 1.x release, prereleases included. GitHub's "latest" release is the legacy SA-MP version.
      select: (releases) => newest(releases.filter((r) => /^1\./.test(r.tag_name))),
      // Releases up to 1.0.0-prerelease2 have a single zip for both platforms.
      windows: (release) => platformZip(release, "windows-x64"),
      linux: (release) => platformZip(release, "linux-x64"),
    },
  };

  function newest(releases) {
    // Numeric collation orders 1.10 after 1.9. A final version goes after its prereleases.
    const key = (r) => (r.tag_name.includes("-") ? r.tag_name : r.tag_name + "~");
    const collator = new Intl.Collator("en", { numeric: true });
    return releases.sort((a, b) => collator.compare(key(b), key(a)))[0];
  }

  function asset(release, matches) {
    return release.assets.find((a) => matches(a.name));
  }

  function platformZip(release, platform) {
    const base = `SampSharp-${release.tag_name}`;
    return (
      asset(release, (name) => name === `${base}-${platform}.zip`) ??
      asset(release, (name) => name === `${base}.zip`)
    );
  }

  async function fill(block) {
    const source = sources[block.dataset.download];
    const note = block.querySelector("[data-note]");

    try {
      const response = await fetch(`https://api.github.com/repos/${source.repository}/releases?per_page=100`, {
        headers: { Accept: "application/vnd.github+json" },
      });
      if (!response.ok) throw new Error(`GitHub responded with ${response.status}`);

      const release = source.select((await response.json()).filter((r) => !r.draft));
      const windows = source.windows(release);
      const linux = source.linux(release);
      if (!windows || !linux) throw new Error(`Release ${release.tag_name} misses a download`);

      block.querySelector('[data-platform="windows"]').href = windows.browser_download_url;
      block.querySelector('[data-platform="linux"]').href = linux.browser_download_url;

      const version = block.querySelector("[data-version]");
      version.textContent = `Version ${release.tag_name.replace(/^v/, "")}`;
      if (release.prerelease) {
        const badge = document.createElement("span");
        badge.className = "badge text-bg-warning";
        badge.textContent = "Prerelease";
        version.append(" ", badge);
      }

      if (windows === linux) {
        note.textContent = "This release has one archive for both platforms.";
        note.hidden = false;
      }

      version.hidden = false;
      block.querySelector("[data-buttons]").hidden = false;
    } catch (error) {
      console.warn(error);
      note.textContent = "The latest version could not be retrieved from GitHub. Download it from the releases page.";
      note.hidden = false;
    }
  }

  document.querySelectorAll("[data-download]").forEach(fill);
})();
