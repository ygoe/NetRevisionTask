using System.IO;

namespace NetRevisionTask
{
	/// <summary>
	/// Provides public API methods.
	/// </summary>
	public class Api
	{
		public static string GetVersion(
			string projectDirectory = null,
			string requiredVcs = null,
			string revisionFormat = null,
			string tagMatch = "v[0-9]*",
			bool removeTagV = true,
			string copyright = null,
			string vcsDirectory = null)
		{
			if (string.IsNullOrEmpty(projectDirectory))
				projectDirectory = Directory.GetCurrentDirectory();
			if (string.IsNullOrEmpty(vcsDirectory))
				vcsDirectory = projectDirectory;
			var logger = new ConsoleLogger();

			var (success, _, informationalVersion, _) = Common.GetVersion(projectDirectory, vcsDirectory, requiredVcs, revisionFormat, tagMatch, removeTagV, copyright ?? "", logger, true);
			if (!success)
			{
				return null;
			}
			return informationalVersion;
		}

		public static string GetShortVersion(
			string projectDirectory = null,
			string requiredVcs = null,
			string revisionFormat = null,
			string tagMatch = "v[0-9]*",
			bool removeTagV = true,
			string copyright = null,
			string vcsDirectory = null)
		{
			if (string.IsNullOrEmpty(projectDirectory))
				projectDirectory = Directory.GetCurrentDirectory();
			if (string.IsNullOrEmpty(vcsDirectory))
				vcsDirectory = projectDirectory;
			var logger = new ConsoleLogger();

			var (success, version, _, _) = Common.GetVersion(projectDirectory, vcsDirectory, requiredVcs, revisionFormat, tagMatch, removeTagV, copyright ?? "", logger, true);
			if (!success)
			{
				return null;
			}
			return version;
		}
	}
}
