using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DevExpress.XtraCharts;
using System.Drawing;

namespace TNG_TaiSan.Classes
{
    class clsChartHelperDev_12
    {
        public static void OneColumnChart(ChartControl chartControl, List<string> series, List<int> quantities, string chartTitleText)
        {
            //if (chartControl == null)
            //    throw new ArgumentNullException(nameof(chartControl));
            //if (dataTable == null)
            //    throw new ArgumentNullException(nameof(dataTable));

            // Clear existing series and data source
            chartControl.Series.Clear();
            // Iterate through rows in the DataTable to create series for each year
            for (int i = 0; i < series.Count; i++)
            {
                string serie = series[i]; // Get the year from the 'series' list
                int quantity = quantities[i]; // Get the quantity from the 'quantities' list

                // Create a new series for the year
                Series chartSeries = new Series(serie, ViewType.Bar);
                chartSeries.Points.Add(new SeriesPoint(serie, quantity)); // Add data point
                chartSeries.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                // Add the series to the chart
                chartControl.Series.Add(chartSeries);
            }

            // Configure the chart title
            ChartTitle chartTitle = new ChartTitle
            {
                Text = chartTitleText,
                Font = new Font("Arial", 10f)
            };

            chartControl.Titles.Clear();
            chartControl.Titles.Add(chartTitle);

            // Refresh the chart to reflect updates
            chartControl.RefreshData();
        }
        
        public static void OneColumnChart(ChartControl chartControl, List<string> series, List<double> quantities, string chartTitleText)
        {
            //if (chartControl == null)
            //    throw new ArgumentNullException(nameof(chartControl));
            //if (dataTable == null)
            //    throw new ArgumentNullException(nameof(dataTable));

            // Clear existing series and data source
            chartControl.Series.Clear();
            // Iterate through rows in the DataTable to create series for each year
            for (int i = 0; i < series.Count; i++)
            {
                string serie = series[i]; // Get the year from the 'series' list
                double quantity = quantities[i]; // Get the quantity from the 'quantities' list

                // Create a new series for the year
                Series chartSeries = new Series(serie, ViewType.Bar);
                chartSeries.Points.Add(new SeriesPoint(serie, quantity)); // Add data point
                chartSeries.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                // Add the series to the chart
                chartControl.Series.Add(chartSeries);
            }

            // Configure the chart title
            ChartTitle chartTitle = new ChartTitle
            {
                Text = chartTitleText,
                Font = new Font("Arial", 10f)
            };

            chartControl.Titles.Clear();
            chartControl.Titles.Add(chartTitle);

            // Refresh the chart to reflect updates
            chartControl.RefreshData();
        }

        public static void TwoColumnChart(ChartControl chartControl,List<string> categories,List<int> quantities1,List<int> quantities2,string series1Name,string series2Name,string chartTitleText)
        {
            // Clear existing series and data source
            chartControl.Series.Clear();

            // Create first series
            Series series1 = new Series(series1Name, ViewType.Bar);
            // Create second series
            Series series2 = new Series(series2Name, ViewType.Bar);

            // Add data points for both series
            for (int i = 0; i < categories.Count; i++)
            {
                string category = categories[i];
                series1.Points.Add(new SeriesPoint(category, quantities1[i]));
                series2.Points.Add(new SeriesPoint(category, quantities2[i]));
            }

            // Configure series properties
            series1.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series2.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

            // Add series to chart
            chartControl.Series.Add(series1);
            chartControl.Series.Add(series2);

            // Configure chart title
            ChartTitle chartTitle = new ChartTitle
            {
                Text = chartTitleText,
                Font = new Font("Arial", 10f)
            };
            chartControl.Titles.Clear();
            chartControl.Titles.Add(chartTitle);

            // Refresh the chart
            chartControl.RefreshData();
        }

        public static void PieChart(ChartControl chartControl, List<string> categories, List<int> quantities, string chartTitleText)
        {
            //    if (chartControl == null)
            //        throw new ArgumentNullException(nameof(chartControl));
            //    if (categories == null || quantities == null || categories.Count != quantities.Count || categories.Count == 0)
            //    {
            //        throw new ArgumentException("Invalid categories or quantities provided.");
            //    }

            // Create Pie Series
            Series series = new Series("Tỷ lệ đơn hàng", ViewType.Pie);

            // Bind data to Series
            for (int i = 0; i < categories.Count; i++)
            {
                string categoryName = categories[i];
                int quantity = quantities[i];

                // Skip values with quantity = 0
                if (quantity > 0)
                {
                    series.Points.Add(new SeriesPoint(categoryName, quantity));
                }
            }

            //
            PieSeriesView view = (PieSeriesView)series.View;
            view.ExplodeMode = PieExplodeMode.All; // Tất cả danh mục nổi bật
            if (series.Points.Count > 0)
            {
                view.ExplodedPoints.Add(series.Points[0]); // Highlight the first category
            }

            // Customize labels
            series.PointOptions.PointView = PointView.ArgumentAndValues; // Show category name and value
            series.PointOptions.ValueNumericOptions.Format = NumericFormat.Percent; // Display value as percentage
            series.PointOptions.ValueNumericOptions.Precision = 2; // Limit to 2 decimal places

            // Add Series to ChartControl
            chartControl.Series.Clear();
            chartControl.Series.Add(series);

            // Customize Legend
            chartControl.Legend.Visible = true;
            chartControl.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            chartControl.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            chartControl.Legend.Direction = LegendDirection.LeftToRight;

            // Configure the chart title
            ChartTitle chartTitle = new ChartTitle
            {
                Text = chartTitleText,
                Font = new Font("Arial", 12f, FontStyle.Bold)
            };

            chartControl.Titles.Clear();
            chartControl.Titles.Add(chartTitle);

            // Refresh the chart to reflect updates
            chartControl.RefreshData();
        }

        public static void PieChart(ChartControl chartControl, List<string> categories, List<double> quantities, string chartTitleText)
        {
            //    if (chartControl == null)
            //        throw new ArgumentNullException(nameof(chartControl));
            //    if (categories == null || quantities == null || categories.Count != quantities.Count || categories.Count == 0)
            //    {
            //        throw new ArgumentException("Invalid categories or quantities provided.");
            //    }

            // Create Pie Series
            Series series = new Series("Tỷ lệ đơn hàng", ViewType.Pie);

            // Bind data to Series
            for (int i = 0; i < categories.Count; i++)
            {
                string categoryName = categories[i];
                double quantity = quantities[i];

                // Skip values with quantity = 0
                if (quantity > 0)
                {
                    series.Points.Add(new SeriesPoint(categoryName, quantity));
                }
            }

            //
            PieSeriesView view = (PieSeriesView)series.View;
            view.ExplodeMode = PieExplodeMode.All; // Tất cả danh mục nổi bật
            if (series.Points.Count > 0)
            {
                view.ExplodedPoints.Add(series.Points[0]); // Highlight the first category
            }

            // Customize labels
            series.PointOptions.PointView = PointView.ArgumentAndValues; // Show category name and value
            series.PointOptions.ValueNumericOptions.Format = NumericFormat.Percent; // Display value as percentage
            series.PointOptions.ValueNumericOptions.Precision = 2; // Limit to 2 decimal places

            // Add Series to ChartControl
            chartControl.Series.Clear();
            chartControl.Series.Add(series);

            // Customize Legend
            chartControl.Legend.Visible = true;
            chartControl.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            chartControl.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            chartControl.Legend.Direction = LegendDirection.LeftToRight;

            // Configure the chart title
            ChartTitle chartTitle = new ChartTitle
            {
                Text = chartTitleText,
                Font = new Font("Arial", 12f, FontStyle.Bold)
            };

            chartControl.Titles.Clear();
            chartControl.Titles.Add(chartTitle);

            // Refresh the chart to reflect updates
            chartControl.RefreshData();
        }

        public static void StackedColumnChart(ChartControl chartControl, List<string> categories, List<string> seriesNames, List<List<double>> quantities, string chartTitleText)
        {
            // Kiểm tra điều kiện đầu vào
            //if (chartControl == null)
            //    throw new ArgumentNullException(nameof(chartControl));
            //if (categories == null || categories.Count == 0)
            //    throw new ArgumentException("Danh sách danh mục (categories) không được để trống.", nameof(categories));
            //if (seriesNames == null || seriesNames.Count == 0)
            //    throw new ArgumentException("Danh sách series (seriesNames) không được để trống.", nameof(seriesNames));
            //if (quantities == null || quantities.Count != seriesNames.Count)
            //    throw new ArgumentException("Số lượng dữ liệu (quantities) phải khớp với số lượng series.", nameof(quantities));
            //if (quantities.Any(q => q.Count != categories.Count))
            //    throw new ArgumentException("Số lượng dữ liệu trong mỗi series phải khớp với số danh mục.");

            // Xóa các Series cũ
            chartControl.Series.Clear();

            // Tạo các Series từ danh sách seriesNames và quantities
            for (int i = 0; i < seriesNames.Count; i++)
            {
                string seriesName = seriesNames[i]; // Lấy tên series
                List<double> seriesQuantities = quantities[i]; // Lấy danh sách số liệu của series

                // Tạo một Series mới cho mỗi nhóm dữ liệu
                Series chartSeries = new Series(seriesName, ViewType.StackedBar);
                for (int j = 0; j < categories.Count; j++)
                {
                    string category = categories[j]; // Lấy tên danh mục (trục X)
                    double value = seriesQuantities[j]; // Lấy giá trị tại danh mục
                    chartSeries.Points.Add(new SeriesPoint(category, value)); // Thêm điểm dữ liệu
                }

                chartSeries.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True; // Hiển thị nhãn
                chartControl.Series.Add(chartSeries); // Thêm Series vào biểu đồ
            }

            // Cấu hình tiêu đề biểu đồ
            ChartTitle chartTitle = new ChartTitle
            {
                Text = chartTitleText,
                Font = new Font("Arial", 10f)
            };

            chartControl.Titles.Clear();
            chartControl.Titles.Add(chartTitle);

            // Làm mới biểu đồ
            chartControl.RefreshData();
        }

        public static void LineChart(ChartControl chartControl, List<string> categories, List<string> seriesNames, List<List<double>> quantities, string chartTitleText)
        {
            chartControl.Series.Clear();

            for (int i = 0; i < seriesNames.Count; i++)
            {
                string seriesName = seriesNames[i];
                List<double> seriesQuantities = quantities[i];

                Series chartSeries = new Series(seriesName, ViewType.Line);
                for (int j = 0; j < categories.Count; j++)
                {
                    chartSeries.Points.Add(new SeriesPoint(categories[j], seriesQuantities[j]));
                }

                chartSeries.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                // Thay LineSeriesLabel bằng SeriesLabelBase hoặc PointSeriesLabel
                SeriesLabelBase label = chartSeries.Label as SeriesLabelBase;
                if (label != null)
                {
                    label.ResolveOverlappingMode = ResolveOverlappingMode.Default;
                }

                chartControl.Series.Add(chartSeries);
            }

            ChartTitle chartTitle = new ChartTitle
            {
                Text = chartTitleText,
                Font = new Font("Arial", 12f, FontStyle.Bold)
            };

            chartControl.Titles.Clear();
            chartControl.Titles.Add(chartTitle);

            //chartControl.CustomDrawSeriesPoint += (s, e) =>
            //{
            //    if (e.SeriesPoint != null)
            //    {
            //        string formattedValue = FormatTienTe(e.SeriesPoint.Values[0]);
            //        if (!string.IsNullOrEmpty(formattedValue))
            //        {
            //            e.LabelText = formattedValue;
            //        }
            //    }
            //};

            chartControl.RefreshData();
        }

        public static void OneColumnChart_V2(ChartControl chartControl, List<string> categories, List<string> seriesNames, List<List<double>> quantities, string chartTitleText)
        {
        
            // Xóa các series cũ
            chartControl.Series.Clear();

            // Thêm từng series vào chart
            for (int i = 0; i < seriesNames.Count; i++)
            {
                // Tạo series mới
                var chartSeries = new Series(seriesNames[i], ViewType.Bar)
                { 
                    LabelsVisibility = DevExpress.Utils.DefaultBoolean.False // Hiển thị nhãn trên cột

                };
                chartSeries.PointOptions.ArgumentNumericOptions.Format = NumericFormat.Number;
                chartSeries.PointOptions.ArgumentNumericOptions.Precision = 0;
                // Thêm dữ liệu từ danh mục (categories) và số liệu (quantities[i])
                for (int j = 0; j < categories.Count; j++)
                {
                    // Đảm bảo dữ liệu trong `quantities[i]` không thiếu giá trị
                    double value = (j < quantities[i].Count) ? quantities[i][j] : 0;
                    chartSeries.Points.Add(new SeriesPoint(categories[j], value));
                }

                // Thêm series vào chart
                chartControl.Series.Add(chartSeries);
            }

            // Cấu hình tiêu đề biểu đồ
            chartControl.Titles.Clear();
            chartControl.Titles.Add(new ChartTitle
            {
                Text = chartTitleText,
                Font = new Font("Arial", 12f, FontStyle.Bold)
            });

            // Làm mới chart
            chartControl.RefreshData();
        }

        private static string FormatTienTe(double value)
        {
            if (value == 0) return "0";

            int trieu = (int)(value / 1000000); // Lấy số triệu
            int tramNghin = ((int)(value % 1000000) / 10000); // Lấy phần chục nghìn

            string result = trieu+"tr";

            if (tramNghin > 0)
                result += tramNghin +"0";
            return result;
        }
    }
}
