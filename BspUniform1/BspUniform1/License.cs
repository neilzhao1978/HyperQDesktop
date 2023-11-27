using LibGit2Sharp;
using LibGit2Sharp.Handlers;
using NPOI.OpenXmlFormats.Dml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;

namespace BspUniform1
{
    class LicenseText
    {
        private string leftNumberLine = "";
        private string increasedLine = "";
        private string meanleassPadding1 = "";
        private string meanleassPadding2 = "";

        static private int TOTAL_LINES = 4;

        static private string repoFilePwd = "goZPZ&&*0T&hjbaICuFHNwBf!UTFdJw0";
        static private string padding1 = "qe5BGgcuLNrJO3p!H@!uf$KkNOR27hUu#sEGG5@B6cgbnTpeuX3d82xLCnW!UoKzwQSNNTMGFhv^d1%NzZxAjK*eno%bWGk&Vt0";
        static private string padding2 = "W@tc5B58B*4aRkjEU@pCic0J^lZ14A^L0^22#Om69RCM5!v$CzkNeTy6o8hYaWJ^VLty5I1kF7UsJ0u#jzSpD@&NlK4B2TPw$&%";
        
        private int leftNumber;
        private int increaseNumber;

        private string fileName;

        public LicenseText(string fileName)
        {
            this.fileName = fileName;
        }
        public int LeftNum
        {
            get { return leftNumber; }
            set { leftNumber = value; }
        }

        public int IncreaseNum
        {
            get { return increaseNumber; }
            set { increaseNumber = value; }
        }

        public string WriteToFile()
        {
            using (StreamWriter sw = new StreamWriter(fileName))
            {
                sw.WriteLine(StringCipher.Encrypt("leftNum=" + LeftNum, repoFilePwd));
                sw.WriteLine(StringCipher.Encrypt("newAddedLicense=" + 0, repoFilePwd));
                sw.WriteLine(StringCipher.Encrypt(meanleassPadding1, repoFilePwd));
                sw.WriteLine(StringCipher.Encrypt(meanleassPadding2, repoFilePwd));
            }
            return "success";
        }
        public string ParseFromFile()
        {
            using (StreamReader reader = new StreamReader(fileName))
            {
                leftNumberLine = StringCipher.Decrypt(reader.ReadLine(), repoFilePwd);
                increasedLine = StringCipher.Decrypt(reader.ReadLine(), repoFilePwd);
                meanleassPadding1 = StringCipher.Decrypt(reader.ReadLine(), repoFilePwd);
                meanleassPadding2 = StringCipher.Decrypt(reader.ReadLine(), repoFilePwd);
            }

            this.LeftNum = getRightPartOfSplitorInString(leftNumberLine, '=');
            this.IncreaseNum = getRightPartOfSplitorInString(increasedLine, '=');

            if(this.LeftNum ==-1 || this.IncreaseNum == -1)
            {
                return "error";
            }

            // this.meanleassPadding1 = DateTime.Now.ToLongDateString() + padding1;
            // this.meanleassPadding2 = padding1 + DateTime.Now.ToLongDateString();

            return "success";
        }
        
        private int getRightPartOfSplitorInString(string str, char splitor)
        {
            int index = str.IndexOf(splitor);
            if (index == -1)
            {
                return -1;
            }
            string leftPart = str.Substring(index+1, str.Length - index -1);

            return int.Parse(leftPart);
        }
    }

    class InternetAvailability
    {
        private const string HostNameOrAddress = "114.114.114.114";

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
    class AutoCommitPusher
    {
        private InternetAvailability internetTest;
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

        public AutoCommitPusher()
        {
            internetTest = new InternetAvailability();
            isInternetAvailable = false;
        }

        public bool IsThreadRunning
        {
            get
            {
                if (testThread == null) return false;
                return testThread.IsAlive;
            }
        }

        public void StartTesting()
        {
            testThread = new Thread(autoPush);
            testThread.Start();
        }

        private void autoPush()
        {
            var absoluteRepoPath = Util.Instance.getAssemblyPath() + repoPath;
            CredentialsHandler credHandler = (_url, _user, _cred) => creds;
            while (true)
            {
                isInternetAvailable = internetTest.IsInternetAvailable();
                var isInited = License.Instance.IsInited();
                if (isInternetAvailable && isInited)
                {
                    using (var repo = new Repository(absoluteRepoPath))
                    {
                        var remote = repo.Network.Remotes["origin"];
                        var machinCode = Util.Instance.getMachineCode();
                        var branch = repo.Branches[machinCode];
                        var remoteBranch = branch.TrackedBranch;

                        var result = Commands.Pull(repo, new Signature("neil", "g_zcm@163.com", DateTimeOffset.Now), new PullOptions
                        {
                            FetchOptions = new FetchOptions { CredentialsProvider = credHandler },
                            MergeOptions = new MergeOptions()
                        });

                        if(result.Status == MergeStatus.FastForward || result.Status == MergeStatus.NonFastForward)
                        {
                            Console.WriteLine("pull result:" + result.Status.ToString());
                            License.Instance.UpdateLicense();
                        }

                        var filter = new CommitFilter
                        {
                            ExcludeReachableFrom = remoteBranch.Tip,
                            IncludeReachableFrom = branch.Tip
                        };
                        var unpushedCommits = repo.Commits.QueryBy(filter);
                        if (unpushedCommits.Count() > 0)
                        {
                            PushOptions pushOptions = new PushOptions { CredentialsProvider = credHandler };
                            repo.Network.Push(branch, pushOptions);
                        }
                    }
                }
                Thread.Sleep(5000 * 60);//
            }
        }
    }

    internal class License 
    {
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

        UsernamePasswordCredentials creds = new UsernamePasswordCredentials()
        {
            Username = "g_zcm@163.com",
            Password = "m!WmEn$k6LVuxH&2vV76"
        };

        // create a thread to test if the internet access is available
        private LicenseText licenseText;
        public string init()
        {
            CredentialsHandler credHandler = (_url, _user, _cred) => creds;

            var co = new CloneOptions { CredentialsProvider = credHandler };

            var absoluteRepoPath = Util.Instance.getAssemblyPath() + repoPath;
            Repository.Clone(repoUrl, absoluteRepoPath, co);
            using (var repo = new Repository(absoluteRepoPath))
            {
                var machinCode = Util.Instance.getMachineCode();
                repo.CreateBranch(machinCode);   // Or repo.Branches.Add("develop", "HEAD");
                var branch = repo.Branches[machinCode];
                if (branch == null)
                {
                    // repository return null object when branch not exists
                    return "cannot create branch";
                }

                Branch currentBranch = Commands.Checkout(repo, branch);
                Commands.Stage(repo, repoFileName);
                Signature author = new Signature(repoUser, repoUser, DateTime.Now);
                Signature committer = author;
                CommitOptions commitOptions = new CommitOptions();
                commitOptions.AllowEmptyCommit = true;
                Commit commit = repo.Commit("init", author, committer, commitOptions);
                Remote remote = repo.Network.Remotes["origin"];
                repo.Branches.Update(branch,
                    b => b.Remote = remote.Name,
                    b => b.UpstreamBranch = branch.CanonicalName);
                PushOptions pushOptions = new PushOptions { CredentialsProvider = credHandler };

                repo.Network.Push(branch, pushOptions);
            }
            this.LoadFromFile();
            this.Parse();
            return "success";
        }

        public bool IsInited()
        {
            // check if the directory license exists
            var absoluteRepoPath = Util.Instance.getAssemblyPath() + repoPath;
            return Directory.Exists(absoluteRepoPath);
        }

        private int LoadFromFile()
        {
            string fileName = Util.Instance.getAssemblyPath() + repoPath + repoFileName;
            licenseText = new LicenseText(fileName);
            return 0;
        }

        public bool Avaliable() {
            if (licenseText == null)
            {
                return false;
            }
            return licenseText.LeftNum > 0;
        }

        public void DescreaseLeftNum() {
            if (licenseText == null)
            {
                return ;
            }
            licenseText.LeftNum -= 1; // test only
        }

        public int LeftNum
        {
            get
            {
                if (licenseText == null)
                {
                    return 0;
                }
                return licenseText.LeftNum; 
            }
            set
            {
                licenseText.LeftNum = value;
            }
        }

        public string UseLicense()
        {
            this.DescreaseLeftNum();
            this.SaveToFile();
            this.AddNewCommit("use license");

            return "success";
        }

        private void Parse() {
            if (licenseText == null)
            {
                return;
            }
            licenseText.ParseFromFile();
        }

        private void SaveToFile() {
            if (licenseText == null)
            {
                return;
            }
            licenseText.WriteToFile();
        }

        public string UpdateLicense()
        {
            if (licenseText == null)
            {
                return "empty license text.";
            }

            LoadFromFile();
            Parse();
            if (licenseText.IncreaseNum == 0)
            {
                return "no new added license.";
            }

            licenseText.LeftNum += licenseText.IncreaseNum;
            licenseText.IncreaseNum = 0;
            this.SaveToFile();
            this.AddNewCommit("Update license");
            return "update success.";

        }

        private string AddNewCommit(string msg)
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

                Commands.Stage(repo, repoFileName);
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

        private License() {}

        private static AutoCommitPusher internetTester = null;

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
                            if(internetTester == null )
                            {
                                internetTester = new AutoCommitPusher();
                                internetTester.StartTesting();
                            }
                        }
                    }
                }
                return instance;
            }
        }
    }
}
