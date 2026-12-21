import Foundation
import ImageIO
import CoreGraphics
let dir = URL(fileURLWithPath:CommandLine.arguments[1])
let wide = CommandLine.arguments.contains("wide")
let medium = CommandLine.arguments.contains("medium")
let w = medium ? 960 : wide ? 2880 : 1440, h = medium ? 540 : wide ? 540 : 360
let name = medium ? "medium" : wide ? "world" : "jog"
let dest = CGImageDestinationCreateWithURL(dir.appendingPathComponent(name+".gif") as CFURL,"com.compuserve.gif" as CFString,128,nil)!
CGImageDestinationSetProperties(dest,[kCGImagePropertyGIFDictionary:[kCGImagePropertyGIFLoopCount:0]] as CFDictionary)
for n in 0..<128 {
 autoreleasepool {
  let file = URL(fileURLWithPath:String(format:"frames/%03d.png",n))
  let image = CGImageSourceCreateImageAtIndex(CGImageSourceCreateWithURL(file as CFURL,nil)!,0,nil)!
  let ctx = CGContext(data:nil,width:w,height:h,bitsPerComponent:8,bytesPerRow:w*4,space:CGColorSpaceCreateDeviceRGB(),bitmapInfo:CGImageAlphaInfo.noneSkipLast.rawValue)!
  if medium { ctx.draw(image.cropping(to:CGRect(x:960,y:0,width:960,height:540))!,in:CGRect(x:0,y:0,width:w,height:h)) } else { for j in 0..<3 {
    let crop = CGRect(x:j*960+(wide ? 0 : 252),y:wide ? 0 : 144,width:w/3,height:h)
    ctx.draw(image.cropping(to:crop)!,in:CGRect(x:j*w/3,y:0,width:w/3,height:h))
  }
  }
  let frame = ctx.makeImage()!
  if n == 56 {
    let poster = CGImageDestinationCreateWithURL(dir.appendingPathComponent(name+".png") as CFURL,"public.png" as CFString,1,nil)!
    CGImageDestinationAddImage(poster,frame,nil)
    precondition(CGImageDestinationFinalize(poster))
  }
  let delay = n%8 == 7 ? 0.04 : 0.03
  CGImageDestinationAddImage(dest,frame,[kCGImagePropertyGIFDictionary:[kCGImagePropertyGIFDelayTime:delay,kCGImagePropertyGIFUnclampedDelayTime:delay]] as CFDictionary)
 }
}
precondition(CGImageDestinationFinalize(dest))
let check = CGImageSourceCreateWithURL(dir.appendingPathComponent(name+".gif") as CFURL,nil)!
precondition(CGImageSourceGetCount(check)==128)
for i in 0..<128 {
 autoreleasepool {
  let img = CGImageSourceCreateImageAtIndex(check,i,nil)!
  precondition(img.width==w && img.height==h)
 }
}
print(name,128,w,h)
