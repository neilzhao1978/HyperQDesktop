using System.Drawing;

namespace GUIUtils.BSPChart
{
	public class SingleAveECGChart : MultiAveChart
	{
		private int _lead;

		public int Lead
		{
			get
			{
				return _lead;
			}
			set
			{
				_lead = value;
			}
		}

		public SingleAveECGChart()
		{
			base.Background.BorderColor = MultiGraphAveChart.BORDER_COLOR;
			base.Background.MajorAxisColor = MultiGraphAveChart.MAJOR_AXIS_COLOR;
			base.Background.MinorAxisColor = MultiGraphAveChart.MINOR_AXIS_COLOR;
			base.Background.Color = Color.Transparent;
			base.Background.BorderWidth = 1;
			base.Rest.Color = MultiGraphAveChart.REST_COLOR;
			base.Signal.Color = MultiGraphAveChart.SIGNAL_COLOR;
			base.Markers.Color = MultiGraphAveChart.MARKER_COLOR;
			base.ShowQRSMarkers = true;
			base.DragMarkerEnabled = true;
			base.NotesCount = 5;
			Note(0).Color = Color.White;
			Note(0).Font = new Font("Tahoma", 8.25f, FontStyle.Bold);
			Note(0).Text = "100mm/sec 40mm/mV";
			Note(0).Location = new Point(210, 2);
			Note(1).Color = Color.White;
			Note(1).Font = new Font("Tahoma", 9f, FontStyle.Bold);
			Note(1).Location = new Point(110, base.Height - 18);
			Note(2).Color = Color.FromArgb(206, 226, 239);
			Note(2).Font = new Font("Tahoma", 10f, FontStyle.Bold);
			Note(2).Text = Resource.RestAvg;
			Note(2).Location = new Point(90, 0);
			Note(3).Color = Color.White;
			Note(3).Font = new Font("Tahoma", 10f, FontStyle.Bold);
			Note(3).Text = "";
			Note(3).Location = new Point(base.Width / 2, 70);
			Note(3).TextCenter = true;
			Note(4).Color = Color.White;
			Note(4).Font = new Font("Tahoma", 10f, FontStyle.Bold);
			Note(4).Text = "";
			Note(4).Location = new Point(base.Width / 2, 84);
			Note(4).TextCenter = true;
			base.Markers.Heigth = 60;
			base.Markers.Width = 2f;
		}

		public override void ResizeChart()
		{
			Note(1).Location = new Point(110, base.Height - 18);
			Note(3).Location = new Point(base.Width / 2, 70);
			Note(4).Location = new Point(base.Width / 2, 84);
			base.ResizeChart();
		}
	}
}
