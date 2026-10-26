using BspUniform1;
using LibGit2Sharp;
using LibGit2Sharp.Handlers;
using ScottPlot.Renderable;
using System;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading;
using System.Windows.Forms;

namespace BspUniform1
{
    class LicenseContext
    {
        private string leftNumberLine = "";
        private string increasedLine = "";
        private string relatedMachineCodeLine = "";
        private string meanleassPadding1 = "";
        private string meanleassPadding2 = "";

        static private int TOTAL_LINES = 4;

        static public string repoFilePwd = "goZPZ&&*0T&hjbaICuFHNwBf!UTFdJw0";
        static private string padding1 = "qe5BGgcuLNrJO3p!H@!uf$KkNOR27hUu#sEGG5@B6cgbnTpeuX3d82xLCnW!UoKzwQSNNTMGFhv^d1%NzZxAjK*eno%bWGk&Vt0";
        static private string padding2 = "W@tc5B58B*4aRkjEU@pCic0J^lZ14A^L0^22#Om69RCM5!v$CzkNeTy6o8hYaWJ^VLty5I1kF7UsJ0u#jzSpD@&NlK4B2TPw$&%";

        private int leftNumber;
        private int increaseNumber;
        private string relatedMachineCode;

        private string licenseFileName;
        private string newAddedFileName;

        public LicenseContext(string fileName, string newAddedFileName)
        {
            this.licenseFileName = fileName;
            this.newAddedFileName = newAddedFileName;
        }
        public int LeftNum
        {
            get { return leftNumber; }
            set { leftNumber = value; }
        }

        public string RelatedMachineCode
        {
            get { return relatedMachineCode; }
            set { relatedMachineCode = value; }
        }

        public int IncreaseNum
        {
            get { return increaseNumber; }
            set { increaseNumber = value; }
        }

        public string WriteToFile()
        {
            using (StreamWriter sw = new StreamWriter(licenseFileName))
            {
                sw.WriteLine(StringCipher.Encrypt("leftNum=" + LeftNum, repoFilePwd));//LeftNum
                sw.WriteLine(StringCipher.Encrypt("newAddedLicense=" + 0, repoFilePwd));
                sw.WriteLine(StringCipher.Encrypt("machineCode=" + Util.Instance.getMachineCode(), repoFilePwd));
                sw.WriteLine(StringCipher.Encrypt(meanleassPadding1, repoFilePwd));
                sw.WriteLine(StringCipher.Encrypt(meanleassPadding2, repoFilePwd));
            }
            return "success";
        }
        public string ParseFromFile()
        {
            using (StreamReader reader = new StreamReader(licenseFileName))
            {
                leftNumberLine = StringCipher.Decrypt(reader.ReadLine(), repoFilePwd);
                increasedLine = StringCipher.Decrypt(reader.ReadLine(), repoFilePwd);
                relatedMachineCodeLine = StringCipher.Decrypt(reader.ReadLine(), repoFilePwd);
                meanleassPadding1 = StringCipher.Decrypt(reader.ReadLine(), repoFilePwd);
                meanleassPadding2 = StringCipher.Decrypt(reader.ReadLine(), repoFilePwd);
            }

            this.LeftNum = int.Parse(getRightPartOfSplitorInString(leftNumberLine, '='));
            this.RelatedMachineCode = getRightPartOfSplitorInString(relatedMachineCodeLine, '=');

            if (File.Exists(newAddedFileName))
            {
                try
                {
                    using (StreamReader reader = new StreamReader(newAddedFileName))
                    {
                        string line = reader.ReadLine();
                        if (line != null)
                        {
                            var newAddedLicense = StringCipher.Decrypt(line, repoFilePwd);
                            this.IncreaseNum = int.Parse(newAddedLicense);
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error: " + e.Message);
                    this.IncreaseNum = 0;
                }
            }
            else
            {
                this.IncreaseNum = 0;
            }


            if (this.LeftNum == -1 || this.IncreaseNum == -1)
            {
                return "error";
            }

            // this.meanleassPadding1 = DateTime.Now.ToLongDateString() + padding1;
            // this.meanleassPadding2 = padding1 + DateTime.Now.ToLongDateString();

            return "success";
        }

        private string getRightPartOfSplitorInString(string str, char splitor)
        {
            int index = str.IndexOf(splitor);
            if (index == -1)
            {
                return "";
            }
            string leftPart = str.Substring(index + 1, str.Length - index - 1);

            return leftPart;
        }
    }

    class InternetAvailability
    {
        private const string HostNameOrAddress = "hyperq.xyz";

        public bool IsInternetAvailable()
        {
            try
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = ping.Send(HostNameOrAddress);
                    return (reply.Status == IPStatus.Success);
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

    class CommitPusher
    {

        private InternetAvailability internetTest = new InternetAvailability();
        private bool isInternetAvailable;
        private Thread testThread = null;
        static private string repoPath = "\\License\\";
        UsernamePasswordCredentials creds = new UsernamePasswordCredentials()
        {
            Username = "g_zcm@163.com",
            Password = "m!WmEn$k6LVuxH&2vV76"
        };

        public bool InternetAvailable
        {
            get { return isInternetAvailable; }
        }

        public bool Push(String branchName)
        {
            var absoluteRepoPath = Util.Instance.getAssemblyPath() + repoPath;
            CredentialsHandler credHandler = (_url, _user, _cred) => creds;

            isInternetAvailable = internetTest.IsInternetAvailable();
            if (!isInternetAvailable)
            {
                License.Log.Warn("License push to branch " + branchName + " skipped: license server not reachable");
                return false;
            }

            var repo = new Repository(absoluteRepoPath);
            var remote = repo.Network.Remotes["origin"];
            var branch = repo.Branches[branchName];
            var remoteBranch = branch.TrackedBranch;

            var result = Commands.Pull(repo, new Signature("neil", "g_zcm@163.com", DateTimeOffset.Now), new PullOptions
            {
                FetchOptions = new FetchOptions { CredentialsProvider = credHandler },
                MergeOptions = new MergeOptions()
            });

            if (result.Status == MergeStatus.FastForward || result.Status == MergeStatus.NonFastForward)
            {
                Console.WriteLine("pull result:" + result.Status.ToString());
            }
            License.Log.Info("License pull on branch " + branchName + ": " + result.Status);

            var filter = new CommitFilter
            {
                ExcludeReachableFrom = remoteBranch.Tip,
                IncludeReachableFrom = branch.Tip
            };
            var unpushedCommits = repo.Commits.QueryBy(filter);
            int unpushedCount = unpushedCommits.ToArray().Length;
            if (unpushedCount > 0)
            {
                PushOptions pushOptions = new PushOptions { CredentialsProvider = credHandler };
                repo.Network.Push(branch, pushOptions);
                License.Log.Info("License pushed " + unpushedCount + " commit(s) on branch " + branchName);
            }
            return true;


        }
    }

    internal class License
    {
        // Never log the repository credentials above or below - only branch names, counts and results.
        internal static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(License));

        private int leftNum;
        private int newAddedLicense = 0;
        private string machineCode;
        static private string repoName = "bsp";
        static private string repoPwd = "m!WmEn$k6LVuxH&2vV76";
        static private string repoUrl = "https://e.coding.net/serverless-100010408279/bsplicense/bspLicense.git";
        static private string repoUser = "g_zcm@qq.com";
        static private string repoBranch = "";
        static private string repoPath = "\\License\\";
        static private string repoFileName = "license.txt";
        static private string repoAddFileName = "addlicense.txt";

        UsernamePasswordCredentials creds = new UsernamePasswordCredentials()
        {
            Username = "g_zcm@163.com",
            Password = "m!WmEn$k6LVuxH&2vV76"
        };

        // create a thread to test if the internet access is available
        private LicenseContext licenseContext;

        public string init()
        {
            CredentialsHandler credHandler = (_url, _user, _cred) => {
                return creds;
            };

            var co = new CloneOptions
            {
                FetchOptions = { CredentialsProvider = credHandler }
            };// todo error here.

            var absoluteRepoPath = Util.Instance.getAssemblyPath() + repoPath;
            if (!Directory.Exists(absoluteRepoPath))
            {
                Log.Info("Cloning the license repository into " + absoluteRepoPath);
                Repository.Clone(repoUrl, absoluteRepoPath, co);
            }

            this.LoadFromFile();
            this.Parse();
            Log.Info("License loaded: " + LeftNum + " point(s) left");
            return "success";
        }

        public bool IsInited()
        {
            // check if the directory license exists
            var absoluteRepoPath = Util.Instance.getAssemblyPath() + repoPath;
            return Directory.Exists(absoluteRepoPath);
        }

        public bool IsRemoteBranchExsists(string branchname)
        {
            var absoluteRepoPath = Util.Instance.getAssemblyPath() + repoPath;
            using (var repo = new Repository(absoluteRepoPath))
            {
                // Get the remote branches
                var remoteBranches = repo.Branches.Where(b => b.IsRemote);

                // Check if the remote branch exists
                bool remoteBranchExists = remoteBranches.Any(b => b.FriendlyName == "origin/" + branchname);

                return remoteBranchExists;
            }
        }

        private bool isRemoteBranchExsits(string branchName)
        {
            var absoluteRepoPath = Util.Instance.getAssemblyPath() + repoPath;
            using (var repo = new Repository(absoluteRepoPath))
            {
                // Get the remote branches
                var remoteBranches = repo.Branches.Where(b => b.IsRemote);

                // Check if the remote branch exists
                bool remoteBranchExists = remoteBranches.Any(b => b.FriendlyName == "origin/" + branchName);

                return remoteBranchExists;
            }
        }

        public bool SwitchToBranch(string branchName)
        {
            CredentialsHandler credHandler = (_url, _user, _cred) => {
                return creds;
            };

            var fo = new FetchOptions
            {
                CredentialsProvider = credHandler
            };

            var absoluteRepoPath = Util.Instance.getAssemblyPath() + repoPath;
            var repo = new Repository(absoluteRepoPath);
            string remoteName = "origin";

            Commands.Fetch(repo, remoteName, new string[] { "refs/heads/"+ branchName }, fo, "Fetch");

            //var remote = repo.Network.Remotes[remoteName];
            var remoteBranch = repo.Branches[$"origin/"+ branchName];

            Branch localBranch = repo.Branches[branchName];
            if (localBranch == null)
            {

                bool isRemoteBranchExists = isRemoteBranchExsits(branchName);
                if(!isRemoteBranchExists)
                {
                    Log.Warn("No license branch for machine code " + branchName + " on the license server");
                    MessageBox.Show("远程文件不存在，请与客服联系");
                    return false;
                }


                localBranch = repo.CreateBranch(branchName, $"refs/remotes/{remoteName}/{branchName}");
                repo.Branches.Update(localBranch,
                    b => b.TrackedBranch = $"refs/remotes/{remoteName}/{branchName}");
            }

            // Optionally, check out the local branch
            Commands.Checkout(repo, localBranch);
            var result = Commands.Pull(repo, new Signature("neil", "g_zcm@163.com", DateTimeOffset.Now), new PullOptions
            {
                FetchOptions = new FetchOptions { CredentialsProvider = credHandler },
                MergeOptions = new MergeOptions()
            });
            this.LoadFromFile();
            this.Parse();
            Log.Info("License branch " + branchName + " checked out (pull " + result.Status + "), " + LeftNum + " point(s) left");
            return true;
        }

        private int LoadFromFile()
        {
            string fileName = Util.Instance.getAssemblyPath() + repoPath + repoFileName;
            string newAddedFileName = Util.Instance.getAssemblyPath() + repoPath + repoAddFileName;
            LicenseContext = new LicenseContext(fileName, newAddedFileName);
            return 0;
        }

        public bool Avaliable()
        {
            return true; // debug only.
            bool rightLicenseFile = LicenseContext.RelatedMachineCode == Util.Instance.getMachineCode();
            if(!rightLicenseFile)
            {
                Log.Warn("License check failed: the license file belongs to another machine code");
                return false;
            }
            bool isAvaliable = License.instance.IsInited();
            if(!isAvaliable)
            {
                Log.Warn("License check failed: the license repository has not been set up");
                return false;
            }
            
            if (LicenseContext == null)
            {
                return false;
            }
            return LicenseContext.LeftNum > 0;
        }

        public string DecreaseLeftNum()
        {
            try
            {
                if (LicenseContext == null)
                {
                    return "decrease failed";
                }
                LicenseContext.LeftNum -= 1; // test only
                return "success";
            }
            catch (Exception ex)
            {
                return "decrease failed";
            }
        }

        public string MergeIncreaseNumToFile(string branchName, int addedNum)
        {
            try
            {
                if (LicenseContext == null || addedNum <= 0)
                {
                    //return "increase failed";
                }

                // check if the file repoAddFileName exists
                string addFileName = Util.Instance.getAssemblyPath() + repoPath + repoAddFileName;
                string fileName = Util.Instance.getAssemblyPath() + repoPath + repoFileName;

                LicenseContext.LeftNum += addedNum;
                LicenseContext.IncreaseNum = 0;
                LicenseContext.WriteToFile();
                if (File.Exists(addFileName))
                {
                    File.Delete(addFileName);
                }
                AddNewCommit("add new license.",isIncrease:true);
                new CommitPusher().Push(branchName);
                Log.Info("License: " + addedNum + " point(s) added on branch " + branchName + ", " + LicenseContext.LeftNum + " left");

                return "success";
            }
            catch (Exception ex)
            {
                Log.Error("Adding " + addedNum + " license point(s) on branch " + branchName + " failed", ex);
                return "increase failed";
            }
        }

        public int LeftNum
        {
            get
            {
                if (LicenseContext == null)
                {
                    return 0;
                }
                return LicenseContext.LeftNum;
            }
            set
            {
                LicenseContext.LeftNum = value;
            }
        }

        public int NewAddedNum
        {
            get
            {
                if (LicenseContext == null)
                {
                    return 0;
                }
                return LicenseContext.IncreaseNum;
            }

        }

        public string UseLicense()
        {
            string resutl = this.DecreaseLeftNum();
            if (resutl != "success")
            {
                Log.Warn("Using a license point failed: " + resutl);
                return resutl;
            }
            this.SaveToFile();
            this.AddNewCommit("use license");
            Log.Info("License point used, " + LeftNum + " left");

            return "success";
        }

        private void Parse()
        {
            if (LicenseContext == null)
            {
                return;
            }
            LicenseContext.ParseFromFile();
        }

        private void SaveToFile()
        {
            if (LicenseContext == null)
            {
                return;
            }
            LicenseContext.WriteToFile();
        }

        /*
        public string UpdateLicense()
        {
            if (LicenseContext == null)
            {
                return "empty license text.";
            }

            LoadFromFile();
            Parse();
            if (LicenseContext.IncreaseNum == 0)
            {
                return "no new added license.";
            }

            LicenseContext.LeftNum += LicenseContext.IncreaseNum;
            LicenseContext.IncreaseNum = 0;
            this.SaveToFile();
            this.AddNewCommit("Update license");
            return "update success.";
        }
        */
        private string AddNewCommit(string msg,bool isIncrease = false)
        {
            var absoluteRepoPath = Util.Instance.getAssemblyPath() + repoPath;
            using (var repo = new Repository(absoluteRepoPath))
            {
                var machinCode = Util.Instance.getMachineCode();
                var branch = repo.Branches[machinCode];
                if (branch == null)
                {
                    return "cannot create branch";
                }

                Commands.Stage(repo, Util.Instance.getAssemblyPath() + repoPath + repoFileName);
                if(isIncrease)
                {
                    Commands.Stage(repo, Util.Instance.getAssemblyPath() + repoPath + repoAddFileName);
                }
                
                Signature author = new Signature(repoUser, repoUser, DateTime.Now);
                Signature committer = author;
                CommitOptions commitOptions = new CommitOptions();
                commitOptions.AllowEmptyCommit = true;
                Commit commit = repo.Commit(msg, author, committer, commitOptions);
                return "commmited update";
            }
        }

        internal void Reload()
        {
            instance.LoadFromFile();
            instance.Parse();
        }

        private static object obj = new object();
        // singleton
        private static License instance = null;

        private License() { }

        public static License Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (obj)
                    {
                        if (instance == null)
                        {
                            instance = new License();
                            if (instance.IsInited())
                            {
                                instance.LoadFromFile();
                                instance.Parse();
                            }
                        }
                    }
                }
                return instance;
            }
        }
        public LicenseContext LicenseContext { get => licenseContext; set => licenseContext = value; }
    }
}
