"""Check both OS policies and byte-preserving data exceptions."""
import unittest
from lesson_text import platform_text


class TextTests(unittest.TestCase):
    def test_platform_line_endings_and_utf8_without_bom(self):
        source=b'\xef\xbb\xbf'+ '日本語\r\nsecond\nthird\r'.encode('utf-8')
        for newline in ['\r\n', '\n']:
            with self.subTest(newline=newline):
                expected=('日本語'+newline+'second'+newline+'third'+newline).encode('utf-8')
                self.assertEqual(platform_text(source,'Source.cs',newline),expected)
                self.assertEqual(platform_text(expected,'Source.cs',newline),expected)

    def test_data_and_binary_files_are_untouched(self):
        for path in ['model.json','data.csv','game.kif','position.sfen','image.png','payload.bin']:
            source=b'\xef\xbb\xbfdata\n\r\n\x00'
            self.assertEqual(platform_text(source,path,'\r\n'),source)


if __name__ == '__main__':
    unittest.main()
