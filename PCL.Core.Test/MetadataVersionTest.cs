using Microsoft.VisualStudio.TestTools.UnitTesting;
using PCL.Core.App;

namespace PCL.Core.Test;

[TestClass]
public class MetadataVersionTest
{
    [TestMethod]
    public void BaseName_FollowsCompilationConfiguration()
    {
#if BETA
        Assert.AreEqual("1.1.0-Beta",
            new LauncherVersionModel("1.1.0", "", 526, "2.12.1").BaseName);
        Assert.AreEqual("1.1.0-SP1-Beta",
            new LauncherVersionModel("1.1.0", "SP1", 526, "2.12.1").BaseName);
        Assert.AreEqual("1.1.0-Beta-hotfix",
            new LauncherVersionModel("1.1.0", "Beta-hotfix", 526, "2.12.1").BaseName);
        Assert.AreEqual("1.1.0-Beta-emergency",
            new LauncherVersionModel("1.1.0", "Beta-emergency", 526, "2.12.1").BaseName);
#else
        Assert.AreEqual("1.1.0",
            new LauncherVersionModel("1.1.0", "", 526, "2.12.1").BaseName);
        Assert.AreEqual("1.1.0-SP1",
            new LauncherVersionModel("1.1.0", "SP1", 526, "2.12.1").BaseName);
        Assert.AreEqual("1.1.0-hotfix",
            new LauncherVersionModel("1.1.0", "hotfix", 526, "2.12.1").BaseName);
        Assert.AreEqual("1.1.0-emergency",
            new LauncherVersionModel("1.1.0", "emergency", 526, "2.12.1").BaseName);
#endif
    }
}
