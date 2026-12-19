using NUnit.Framework;

using Stampeded.Core.Review;

namespace Stampeded.Core.Tests;

public class ViewedSyncTests
{
	[Test]
	public void ATickOnEitherSideEndsUpOnBoth()
	{
		var here = new HashSet<string> { "both.cs", "here.cs" };
		var onHost = new HashSet<string> { "both.cs", "host.cs", "not-in-the-change.cs" };

		var (markHere, markOnHost) = ViewedSync.Merge(
			["both.cs", "here.cs", "host.cs", "neither.cs"], here.Contains, onHost);

		Assert.That(markHere, Is.EqualTo(new[] { "host.cs" }));
		Assert.That(markOnHost, Is.EqualTo(new[] { "here.cs" }));
	}

	[Test]
	public void StoreReconcilesTheWholeChangeUnderAScope()
	{
		string dir = Path.Combine(Path.GetTempPath(), "stampeded-test-" + Guid.NewGuid().ToString("N"));
		try
		{
			var store = new ReviewStateStore(dir);
			store.Open("repo", 1, "sha-head", "sha-base");
			store.OpenCommitScope("repo", "commit-sha-0123456789");

			store.SetViewedInReview("a.cs", true);

			Assert.That(store.IsViewed("a.cs"), Is.False, "the commit's own flags are untouched");
			Assert.That(store.IsViewedInReview("a.cs"), Is.True);
			var reopened = new ReviewStateStore(dir);
			reopened.Open("repo", 1, "sha-head", "sha-base");
			Assert.That(reopened.IsViewed("a.cs"), Is.True, "written to the review's own file");
		}
		finally
		{
			TempDirectory.Delete(dir);
		}
	}
}
