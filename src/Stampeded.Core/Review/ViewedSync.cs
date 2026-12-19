namespace Stampeded.Core.Review;

/// <summary>
/// Reconciles the review's own viewed flags with the ones the pull-request host keeps for the
/// reader, when a review is opened.
///
/// A tick on either side wins. Losing one would send the reader back through a file they
/// already read; keeping one only takes an unticking made on the other side while this one was
/// closed, which is the rarer act and the cheaper one to repeat. Neither side can tell a file
/// never ticked from one ticked and taken back, so there is nothing better to go on.
/// </summary>
public static class ViewedSync
{
	public static (IReadOnlyList<string> MarkHere, IReadOnlyList<string> MarkOnHost) Merge(
		IEnumerable<string> paths, Func<string, bool> viewedHere, IReadOnlySet<string> viewedOnHost)
	{
		var here = new List<string>();
		var onHost = new List<string>();
		foreach (string path in paths)
		{
			bool local = viewedHere(path);
			bool remote = viewedOnHost.Contains(path);
			if (remote && !local)
				here.Add(path);
			else if (local && !remote)
				onHost.Add(path);
		}
		return (here, onHost);
	}
}
