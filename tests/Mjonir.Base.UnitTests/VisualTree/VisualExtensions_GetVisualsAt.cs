using System;
using System.Linq;
using Mjonir.Controls;
using Mjonir.Layout;
using Mjonir.Media;
using Mjonir.Rendering;
using Mjonir.UnitTests;
using Mjonir.VisualTree;
using Xunit;

namespace Mjonir.Base.UnitTests.VisualTree
{
    public class VisualExtensions_GetVisualsAt
    {
        [Fact]
        public void Should_Find_Control()
        {
            Border target;
            using var services = new CompositorTestServices(new Size(200, 200))
            {
                TopLevel =
                {
                    Content = new StackPanel
                    {
                        Background = null,
                        Children =
                        {
                            (target = new Border
                            {
                                Width = 100,
                                Height = 200,
                                Background = Brushes.Red,
                            }),
                            new Border
                            {
                                Width = 100,
                                Height = 200,
                                Background = Brushes.Green,
                            }
                        },
                        Orientation = Orientation.Horizontal,
                    }
                }
            };

            services.RunJobs();
            var result = target.GetVisualsAt(new Point(50, 50));

            Assert.Same(target, result.Single());

        }

        [Fact]
        public void Should_Find_Control_With_Geometry()
        {
            Border target;
            using var services = new CompositorTestServices(new Size(200, 200))
            {
                TopLevel =
                {
                    Content = new StackPanel
                    {
                        Background = null,
                        Children =
                        {
                            (target = new Border
                            {
                                Width = 100,
                                Height = 200,
                                Background = Brushes.Red,
                            }),
                            new Border
                            {
                                Width = 100,
                                Height = 200,
                                Background = Brushes.Green,
                            }
                        },
                        Orientation = Orientation.Horizontal,
                    }
                }
            };

            services.RunJobs();
            var geo = new RectangleGeometry(target.Bounds);
            var result = target.GetVisualsAt(geo);

            Assert.Equal(new GeometryHitTestResult(target, IntersectionResult.FullyInside), result.Single());
        }

        [Fact]
        public void Should_Not_Find_Sibling_Control()
        {
            Border target;
            using var services = new CompositorTestServices(new Size(200, 200))
            {
                TopLevel =
                {
                    Content = new StackPanel
                    {
                        Background = Brushes.White,
                        Children =
                        {
                            (target = new Border
                            {
                                Width = 100,
                                Height = 200,
                                Background = Brushes.Red,
                            }),
                            new Border
                            {
                                Width = 100,
                                Height = 200,
                                Background = Brushes.Green,
                            }
                        },
                        Orientation = Orientation.Horizontal,
                    }
                }
            };
            services.RunJobs();
            var result = target.GetVisualsAt(new Point(150, 50));

            Assert.Empty(result);
        }
    }
}
