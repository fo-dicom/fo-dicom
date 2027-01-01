// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using FellowOakDicom.Imaging;
using SkiaSharp;
using SkiaSharp.Internals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Xunit;

namespace FellowOakDicom.Tests.Imaging
{
    public class SkiaSharpImageTests
    {

        [Fact]
        public void Render_DisposesIntermediateSKImage()
        {
            using var image = new SkiaSharpImage(64, 48);
            var liveBefore = GetLiveSKImages();

            image.Render(4, false, false, 0);

            var leftAlive = GetLiveSKImages().Except(liveBefore).ToList();
            image.RenderedImage.Dispose();
            Assert.Empty(leftAlive);
        }

        [Fact]
        public void Render_DoesNotCopyPixelsIntoManagedArray()
        {
            using (var warmUp = new SkiaSharpImage(256, 256))
            {
                warmUp.Render(4, false, false, 0);
                warmUp.RenderedImage.Dispose();
            }

            using var image = new SkiaSharpImage(256, 256);
            var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();

            image.Render(4, false, false, 0);

            var allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
            image.RenderedImage.Dispose();
            Assert.True(allocated < image.Pixels.ByteSize,
                $"Render allocated {allocated} managed bytes for {image.Pixels.ByteSize} bytes of pixels.");
        }

        [Fact]
        public void Render_BitmapHasPixelsOfImage_AlsoAfterImageIsDisposed()
        {
            const int width = 61;
            const int height = 47;
            SKColor[] expected;
            SKBitmap bitmap;

            using (var image = new SkiaSharpImage(width, height))
            {
                // Opaque pixels, as DicomImage renders them: they read back from the bitmap without loss.
                var data = image.Pixels.Data;
                for (var i = 0; i < data.Length; i++)
                {
                    data[i] = unchecked((int)(0xFF000000u | ((uint)i * 0x9E3779B1u >> 8)));
                }
                expected = data.Select(argb => new SKColor((uint)argb)).ToArray();

                image.Render(4, false, false, 0);
                bitmap = image.AsSKBitmap();
            }

            // The caller owns the rendered bitmap: disposing the image neither disposes it nor changes its pixels.
            using (bitmap)
            {
                Assert.NotEqual(IntPtr.Zero, bitmap.Handle);
                Assert.Equal(width, bitmap.Width);
                Assert.Equal(height, bitmap.Height);
                Assert.Equal(SKImageInfo.PlatformColorType, bitmap.ColorType);
                Assert.Equal(SKAlphaType.Premul, bitmap.AlphaType);
                Assert.Equal(expected, bitmap.Pixels);
            }
        }

        /// <summary>
        /// Returns the SKImage instances that are not disposed yet. SkiaSharp keeps every SKImage in its
        /// internal handle dictionary until the image is disposed or finalized.
        /// </summary>
        private static List<SKImage> GetLiveSKImages()
        {
            var handleDictionary = typeof(SKObject).Assembly.GetType("SkiaSharp.HandleDictionary");
            Assert.NotNull(handleDictionary);
            var instances = handleDictionary
                .GetField("instances", BindingFlags.NonPublic | BindingFlags.Static)?
                .GetValue(null) as Dictionary<IntPtr, WeakReference>;
            var instancesLock = handleDictionary
                .GetField("instancesLock", BindingFlags.NonPublic | BindingFlags.Static)?
                .GetValue(null) as IPlatformLock;
            Assert.NotNull(instances);
            Assert.NotNull(instancesLock);

            instancesLock.EnterReadLock();
            try
            {
                return instances.Values
                    .Select(reference => reference.Target)
                    .OfType<SKImage>()
                    .Where(skImage => skImage.Handle != IntPtr.Zero)
                    .ToList();
            }
            finally
            {
                instancesLock.ExitReadLock();
            }
        }

    }
}
