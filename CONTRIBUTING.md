# Contributing to NativeAdMob

Authors and reviewers follow the [RiseOn contribution rules](https://github.com/riseongamestudio/upm/blob/2b004f776245e3efb0ca7628f8d97dadb0a71fee/CONTRIBUTING.md). The launcher, lint workflow and release workflow are pinned to `2b004f776245e3efb0ca7628f8d97dadb0a71fee`. Update the SHA and bundle digest together through the official `update-tooling` command after reviewing the tooling diff.

Use Python 3.11 or newer. Run `python tools/riseon.py bootstrap`, then install the requirements at the path it reports. The launcher verifies its tooling SHA and bundle digest before delegation. A matching verified UPM checkout can be supplied with the launcher's `--tooling-root` option. Integration acceptance includes a fresh bootstrap without a pre-existing cache and a public tooling-pin check.

```text
python tools/riseon.py check --all --worktree --repository riseongamestudio/NativeAdMob
python tools/riseon.py check --all --ref HEAD --repository riseongamestudio/NativeAdMob
```

Record behavior and migration changes under `[Unreleased]`. Check links, dependencies and C# source bytes: UTF-8 BOM, CRLF and no final newline. Preserve existing asset GUIDs. Reviewers inspect actual no-Odin and with-Odin Editor, Android and iOS results from the [sandbox](https://github.com/riseongamestudio/upm/blob/2b004f776245e3efb0ca7628f8d97dadb0a71fee/docs/sandbox.md). UI and native changes require the relevant rendered images, interaction or build/device proof. Static lint does not replace those checks.

Follow the [release process](https://github.com/riseongamestudio/upm/blob/2b004f776245e3efb0ca7628f8d97dadb0a71fee/docs/standards/release.md): commit the source, verify dependency closure and perform a dry-run before authorized remote operations. Lint reads the repository without publication secrets. The release archive excludes launcher, workflows and tooling configuration through export-ignore; source reconciliation must preserve these files even though they are absent from that archive.
