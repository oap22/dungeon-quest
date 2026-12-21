// macOS preview encoder. Feed it the 120 Godot viewport frames.
import Foundation
import AVFoundation
import ImageIO
import UniformTypeIdentifiers
let root = URL(fileURLWithPath: FileManager.default.currentDirectoryPath)
let mov = root.appendingPathComponent("crossing.mp4")
let writer = try AVAssetWriter(outputURL: mov, fileType: .mp4)
let input = AVAssetWriterInput(mediaType: .video, outputSettings: [
    AVVideoCodecKey: AVVideoCodecType.h264, AVVideoWidthKey: 1152, AVVideoHeightKey: 648,
    AVVideoCompressionPropertiesKey: [AVVideoAverageBitRateKey: 12000000,AVVideoMaxKeyFrameIntervalKey:32]])
let adaptor = AVAssetWriterInputPixelBufferAdaptor(assetWriterInput: input,
    sourcePixelBufferAttributes:[kCVPixelBufferPixelFormatTypeKey as String: kCVPixelFormatType_32BGRA,
        kCVPixelBufferWidthKey as String:1152,kCVPixelBufferHeightKey as String:648])
writer.add(input)
guard writer.startWriting() else {fatalError(String(describing:writer.error))}
writer.startSession(atSourceTime: .zero)
let url = root.appendingPathComponent("detail.gif")
let gif = CGImageDestinationCreateWithURL(url as CFURL,UTType.gif.identifier as CFString,120,nil)!
CGImageDestinationSetProperties(gif,[kCGImagePropertyGIFDictionary:[kCGImagePropertyGIFLoopCount:0]] as CFDictionary)
for i in 0..<120 {
    autoreleasepool {
        let file = root.appendingPathComponent(String(format:"godot/.godot/pass%03d.png",i))
        let frame = CGImageSourceCreateImageAtIndex(CGImageSourceCreateWithURL(file as CFURL,nil)!,0,nil)!
        precondition(frame.width==1152 && frame.height==648)
        let detail=frame.cropping(to:CGRect(x:388,y:273,width:376,height:296))!
        CGImageDestinationAddImage(gif,detail,[kCGImagePropertyGIFDictionary:[kCGImagePropertyGIFDelayTime:i%8==7 ? 0.04:0.03]] as CFDictionary)
        while !input.isReadyForMoreMediaData {
            precondition(writer.status == .writing)
            Thread.sleep(forTimeInterval: 0.005)
        }
        var buf: CVPixelBuffer?
        precondition(CVPixelBufferPoolCreatePixelBuffer(nil,adaptor.pixelBufferPool!,&buf)==kCVReturnSuccess)
        CVPixelBufferLockBaseAddress(buf!,[])
        let ctx=CGContext(data:CVPixelBufferGetBaseAddress(buf!),width:1152,height:648,bitsPerComponent:8,
            bytesPerRow:CVPixelBufferGetBytesPerRow(buf!),space:CGColorSpaceCreateDeviceRGB(),
            bitmapInfo:CGBitmapInfo.byteOrder32Little.rawValue | CGImageAlphaInfo.premultipliedFirst.rawValue)!
        ctx.draw(frame,in:CGRect(x:0,y:0,width:1152,height:648))
        CVPixelBufferUnlockBaseAddress(buf!,[])
        precondition(adaptor.append(buf!,withPresentationTime:CMTime(value:Int64(i),timescale:32)))
    }
}
precondition(CGImageDestinationFinalize(gif))
input.markAsFinished()
writer.endSession(atSourceTime:CMTime(value:120,timescale:32))
let semaphore=DispatchSemaphore(value:0)
writer.finishWriting { semaphore.signal() }
semaphore.wait()
precondition(writer.status == .completed)
precondition(CGImageSourceGetCount(CGImageSourceCreateWithURL(url as CFURL,nil)!)==120)
let video=AVURLAsset(url:mov)
let track=video.tracks(withMediaType:.video)[0]
precondition(abs(video.duration.seconds-3.75)<0.01)
let reader=try AVAssetReader(asset:video)
let output=AVAssetReaderTrackOutput(track:track,outputSettings:nil)
reader.add(output)
precondition(reader.startReading())
var samples=0
while output.copyNextSampleBuffer() != nil { samples+=1 }
precondition(samples==120)
print("Verified 120 video samples and 120 GIF frames at 32 fps")
