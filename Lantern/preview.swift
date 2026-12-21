import Foundation
import ImageIO
import CoreGraphics
let dir = URL(fileURLWithPath:CommandLine.arguments[1])
let w=960,h=540
let name="LanternRain"
let dest = CGImageDestinationCreateWithURL(dir.appendingPathComponent(name+".gif") as CFURL,"com.compuserve.gif" as CFString,245,nil)!
CGImageDestinationSetProperties(dest,[kCGImagePropertyGIFDictionary:[kCGImagePropertyGIFLoopCount:0]] as CFDictionary)
for n in 0..<245 {
 autoreleasepool {
  let file = URL(fileURLWithPath:String(format:"shots/%03d.png",n))
  let image = CGImageSourceCreateImageAtIndex(CGImageSourceCreateWithURL(file as CFURL,nil)!,0,nil)!
  let ctx = CGContext(data:nil,width:w,height:h,bitsPerComponent:8,bytesPerRow:w*4,space:CGColorSpaceCreateDeviceRGB(),bitmapInfo:CGImageAlphaInfo.noneSkipLast.rawValue)!
  ctx.interpolationQuality = .none
  ctx.draw(image,in:CGRect(x:0,y:0,width:w,height:h))
  let frame = ctx.makeImage()!
  if n == 132 {
    let poster = CGImageDestinationCreateWithURL(dir.appendingPathComponent(name+".png") as CFURL,"public.png" as CFString,1,nil)!
    CGImageDestinationAddImage(poster,frame,nil)
    precondition(CGImageDestinationFinalize(poster))
  }
  let delay = n%7 == 6 ? 0.02 : 0.03
  CGImageDestinationAddImage(dest,frame,[kCGImagePropertyGIFDictionary:[kCGImagePropertyGIFDelayTime:delay,kCGImagePropertyGIFUnclampedDelayTime:delay]] as CFDictionary)
 }
}
precondition(CGImageDestinationFinalize(dest))
let check = CGImageSourceCreateWithURL(dir.appendingPathComponent(name+".gif") as CFURL,nil)!
precondition(CGImageSourceGetCount(check)==245)
for i in 0..<245 {
 autoreleasepool {
  let img = CGImageSourceCreateImageAtIndex(check,i,nil)!
  precondition(img.width==w && img.height==h)
 }
}
print(name,245,w,h)
