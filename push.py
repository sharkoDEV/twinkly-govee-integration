import os
import subprocess
import sys


def run(cmd: str) -> int:
    print(f"> {cmd}")
    return subprocess.call(cmd, shell=True)


def main() -> int:
    if run("git rev-parse --is-inside-work-tree >NUL 2>NUL") != 0:
        print("Error: not a git repository. Run this script from the repo root.")
        return 1

    remote = os.environ.get("GIT_REMOTE", "origin")
    branch = os.environ.get("GIT_BRANCH", "main")
    commit_msg = os.environ.get("GIT_COMMIT_MSG", "Initial commit")

    if run("git status --short") != 0:
        return 1

    # Create initial commit if none exist yet.
    if run("git rev-parse --verify HEAD >NUL 2>NUL") != 0:
        if run("git add -A") != 0:
            return 1
        if run(f'git commit -m "{commit_msg}"') != 0:
            return 1
        # Ensure we are on the requested branch.
        if run(f"git branch -M {branch}") != 0:
            return 1

    if run(f"git push {remote} {branch}") != 0:
        print("Push failed. If the branch does not exist, try:")
        print(f"  git push -u {remote} {branch}")
        return 1

    return 0


if __name__ == "__main__":
    sys.exit(main())
