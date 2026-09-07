using LibGit2Sharp;

namespace ZZZ_PS_Launcher
{
    public class GitController
    {
        private readonly string _repoPath;

        public GitController(string repoPatch)
        {
            _repoPath = repoPatch;
        }

        public bool IsRepoExist()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_repoPath))
                {
                    return false;
                }

                using Repository testObj = new(_repoPath);
            }
            catch (RepositoryNotFoundException)
            {
                return false;
            }

            return true;
        }

        public async Task Pull()
        {
            await Task.Run(() =>
            {
                using var repo = new Repository(_repoPath);
                repo.Reset(ResetMode.Hard, repo.Head.Tip);

                var fetchOptions = new FetchOptions
                {
                    
                };

                Commands.Fetch(repo, "origin", Array.Empty<string>(), fetchOptions, null);
                string currentBranchName = repo.Head.FriendlyName;
                Branch remoteBranch = repo.Branches[$"origin/{currentBranchName}"];

                if (remoteBranch == null)
                {
                    throw new InvalidOperationException($"На сервере 'origin' не найдена ветка '{currentBranchName}' для слияния.");
                }

                if (repo.Head.TrackedBranch == null)
                {
                    repo.Branches.Update(repo.Head, b => b.UpstreamBranch = remoteBranch.CanonicalName);
                }

                var signature = repo.Config.BuildSignature(DateTimeOffset.Now)
                                ?? new Signature("GitController", "gitcontroller@local", DateTimeOffset.Now);

                MergeResult mergeResult = repo.Merge(remoteBranch, signature, new MergeOptions());

                if (mergeResult.Status == MergeStatus.Conflicts)
                {
                    repo.Reset(ResetMode.Hard, repo.Head.Tip);
                    throw new InvalidOperationException("Возникли конфликты при слиянии. Изменения были сброшены.");
                }
            });
        }

        public async Task Fetch()
        {
            await Task.Run(() =>
            {
                using var repo = new Repository(_repoPath);
                repo.Reset(ResetMode.Hard, repo.Head.Tip);
                var options = new FetchOptions()
                {
                    Prune = true
                };
                Commands.Fetch(repo, "origin", Array.Empty<string>(), options, null);
                repo.Reset(ResetMode.Hard, repo.Head.Tip);
            });
        }

        public async Task SetBranch(string branchName)
        {
            await Task.Run(() =>
            {
                using var repo = new Repository(_repoPath);
                Branch targetBranch = repo.Branches[branchName];

                if (targetBranch != null)
                {
                    Commands.Checkout(repo, targetBranch);
                }
                else
                {
                    Branch remoteBranch = repo.Branches[$"origin/{branchName}"];
                    if (remoteBranch != null)
                    {
                        Branch localBranch = repo.CreateBranch(branchName, remoteBranch.Tip);
                        repo.Branches.Update(localBranch, b => b.UpstreamBranch = remoteBranch.CanonicalName);
                        Commands.Checkout(repo, localBranch);
                    }
                    else
                    {
                        throw new InvalidOperationException($"Ветка с именем '{branchName}' не найдена.");
                    }
                }
            });
        }

        public Branch GetCurrentBranch()
        {
            if (IsRepoExist() == false)
            {
                return null;
            }

            using var repo = new Repository(_repoPath);
            return repo.Head;
        }

        public List<Branch> GetAllBranches()
        {
            if (IsRepoExist() == false)
            {
                return new List<Branch>();
            }

            using var repo = new Repository(_repoPath);
            var remoteBranches = repo.Branches
                .Where(b => b.IsRemote && !b.FriendlyName.EndsWith("/HEAD"))
                .ToList();

            foreach (var remoteBranch in remoteBranches)
            {
                string branchName = remoteBranch.FriendlyName.Replace("origin/", "");

                if (string.Equals(branchName, "HEAD", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Branch existingLocalBranch = repo.Branches[branchName];

                if (existingLocalBranch == null)
                {
                    Branch localBranch = repo.CreateBranch(branchName, remoteBranch.Tip);
                    repo.Branches.Update(localBranch, b => b.UpstreamBranch = remoteBranch.CanonicalName);
                }
                else if (existingLocalBranch.CanonicalName.StartsWith("refs/heads/") && existingLocalBranch.TrackedBranch == null)
                {
                    repo.Branches.Update(existingLocalBranch, b => b.UpstreamBranch = remoteBranch.CanonicalName);
                }
            }

            return repo.Branches
                .Where(b => !b.IsRemote && b.CanonicalName.StartsWith("refs/heads/"))
                .ToList();
        }
    }
}